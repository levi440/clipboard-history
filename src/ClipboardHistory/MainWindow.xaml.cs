using System.Windows;
using System.Windows.Input;
using ClipboardHistory.Services;
using ClipboardHistory.ViewModels;

namespace ClipboardHistory;

/// <summary>
/// 主窗口
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly ClipboardMonitor _clipboardMonitor;
    private readonly HotKeyService _hotKeyService;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = (MainViewModel)DataContext;
        _clipboardMonitor = new ClipboardMonitor();
        _hotKeyService = new HotKeyService();

        // 绑定剪贴板事件
        _clipboardMonitor.OnNewClipboardItem += item =>
        {
            _viewModel.AddNewItem(item);
        };

        // 绑定快捷键事件
        _hotKeyService.OnHotKeyPressed += () =>
        {
            Dispatcher.Invoke(() =>
            {
                if (IsVisible)
                {
                    Hide();
                }
                else
                {
                    Show();
                    Activate();
                    WindowState = WindowState.Normal;
                    PositionWindowNearCursor();
                }
            });
        };
    }

    /// <summary>
    /// 窗口加载完成
    /// </summary>
    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        // 启动剪贴板监听
        _clipboardMonitor.Start(this);

        // 注册全局快捷键
        _hotKeyService.Register(this);

        // 加载历史记录
        await _viewModel.LoadHistoryAsync();

        // 启动定时清理
        StartCleanupTimer();
    }

    /// <summary>
    /// 窗口关闭
    /// </summary>
    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        // 隐藏而不是关闭
        e.Cancel = true;
        Hide();
    }

    /// <summary>
    /// 标题栏拖拽
    /// </summary>
    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DragMove();
    }

    /// <summary>
    /// 最小化按钮
    /// </summary>
    private void BtnMinimize_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    /// <summary>
    /// 关闭按钮（隐藏到托盘）
    /// </summary>
    private void BtnClose_Click(object sender, RoutedEventArgs e)
    {
        Hide();
    }

    /// <summary>
    /// 搜索框回车
    /// </summary>
    private async void TxtSearch_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            await _viewModel.LoadHistoryAsync();
        }
    }

    /// <summary>
    /// 在鼠标附近定位窗口
    /// </summary>
    private void PositionWindowNearCursor()
    {
        var mousePos = System.Windows.Forms.Cursor.Position;
        var screenWidth = SystemParameters.PrimaryScreenWidth;
        var screenHeight = SystemParameters.PrimaryScreenHeight;

        var left = mousePos.X - Width / 2;
        var top = mousePos.Y - Height / 2;

        // 确保窗口在屏幕内
        if (left < 0) left = 0;
        if (top < 0) top = 0;
        if (left + Width > screenWidth) left = screenWidth - Width;
        if (top + Height > screenHeight) top = screenHeight - Height;

        Left = left;
        Top = top;
    }

    /// <summary>
    /// 启动定时清理
    /// </summary>
    private void StartCleanupTimer()
    {
        var timer = new System.Windows.Threading.DispatcherTimer
        {
            Interval = TimeSpan.FromHours(1) // 每小时检查一次
        };
        timer.Tick += async (s, e) =>
        {
            await _clipboardMonitor.CleanupExpiredAsync(10);
        };
        timer.Start();
    }
}
