using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using Clipboard = System.Windows.Clipboard;
using ClipboardHistory.Data;
using ClipboardHistory.Models;

namespace ClipboardHistory.Services;

/// <summary>
/// 剪贴板监听服务
/// </summary>
public class ClipboardMonitor : IDisposable
{
    private readonly ClipboardRepository _repository;
    private readonly string _imageDirectory;
    private IntPtr _hwnd;
    private bool _isMonitoring;
    private string? _lastClipboardText;
    private DateTime _lastChangeTime = DateTime.MinValue;

    // Win32 API
    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AddClipboardFormatListener(IntPtr hwnd);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

    private const int WM_CLIPBOARDUPDATE = 0x031D;

    public event Action<ClipboardItem>? OnNewClipboardItem;

    public ClipboardMonitor()
    {
        _repository = new ClipboardRepository();
        _imageDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Images");
        if (!Directory.Exists(_imageDirectory))
            Directory.CreateDirectory(_imageDirectory);
    }

    /// <summary>
    /// 启动监听
    /// </summary>
    public void Start(Window window)
    {
        var helper = new WindowInteropHelper(window);
        _hwnd = helper.Handle;

        var source = HwndSource.FromHwnd(_hwnd);
        source?.AddHook(WndProc);

        _isMonitoring = AddClipboardFormatListener(_hwnd);
    }

    /// <summary>
    /// 停止监听
    /// </summary>
    public void Stop()
    {
        if (_isMonitoring)
        {
            RemoveClipboardFormatListener(_hwnd);
            _isMonitoring = false;
        }
    }

    /// <summary>
    /// 处理窗口消息
    /// </summary>
    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_CLIPBOARDUPDATE)
        {
            // 防抖：100ms 内不重复处理
            if ((DateTime.Now - _lastChangeTime).TotalMilliseconds < 100)
            {
                handled = true;
                return IntPtr.Zero;
            }
            _lastChangeTime = DateTime.Now;

            ProcessClipboard();
            handled = true;
        }
        return IntPtr.Zero;
    }

    /// <summary>
    /// 处理剪贴板内容
    /// </summary>
    private void ProcessClipboard()
    {
        try
        {
            if (!Clipboard.ContainsText() && !Clipboard.ContainsImage())
                return;

            if (Clipboard.ContainsText())
            {
                var text = Clipboard.GetText();
                if (string.IsNullOrWhiteSpace(text) || text == _lastClipboardText)
                    return;

                _lastClipboardText = text;
                SaveTextContent(text);
            }
            else if (Clipboard.ContainsImage())
            {
                SaveImageContent();
            }
        }
        catch { /* 忽略剪贴板访问异常 */ }
    }

    /// <summary>
    /// 保存文字内容
    /// </summary>
    private async void SaveTextContent(string text)
    {
        // 检查是否重复
        if (await _repository.ExistsAsync(text: text))
            return;

        var preview = text.Length > 100 ? text[..100] : text;
        var item = new ClipboardItem
        {
            ContentType = ContentType.Text,
            ContentText = text,
            PreviewText = preview,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        var saved = await _repository.AddAsync(item);
        OnNewClipboardItem?.Invoke(saved);
    }

    /// <summary>
    /// 保存图片内容
    /// </summary>
    private async void SaveImageContent()
    {
        try
        {
            var image = Clipboard.GetImage();
            if (image == null) return;

            // 生成唯一文件名
            var fileName = $"{Guid.NewGuid():N}.png";
            var filePath = Path.Combine(_imageDirectory, fileName);

            // 保存原图
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(image));
                encoder.Save(fileStream);
            }

            // 检查是否重复
            if (await _repository.ExistsAsync(imagePath: filePath))
            {
                File.Delete(filePath);
                return;
            }

            var item = new ClipboardItem
            {
                ContentType = ContentType.Image,
                ContentPath = filePath,
                PreviewText = "[图片]",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            var saved = await _repository.AddAsync(item);
            OnNewClipboardItem?.Invoke(saved);
        }
        catch { /* 忽略图片保存异常 */ }
    }

    /// <summary>
    /// 清理过期记录
    /// </summary>
    public async Task CleanupExpiredAsync(int days = 10)
    {
        await _repository.CleanupExpiredAsync(days);
    }

    public void Dispose()
    {
        Stop();
    }
}
