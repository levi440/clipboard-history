using System.Drawing;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using ClipboardHistory.Services;
using Application = System.Windows.Application;
using MessageBox = System.Windows.MessageBox;

namespace ClipboardHistory;

/// <summary>
/// 应用程序入口
/// </summary>
public partial class App : Application
{
    private NotifyIcon? _notifyIcon;
    private MainWindow? _mainWindow;
    private Mutex? _mutex;

    /// <summary>
    /// 应用程序启动
    /// </summary>
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        // 单实例检测
        _mutex = new Mutex(true, "ClipboardHistory_SingleInstance", out bool isNewInstance);
        if (!isNewInstance)
        {
            MessageBox.Show("程序已在运行中！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            Shutdown();
            return;
        }

        // 创建托盘图标
        CreateNotifyIcon();

        // 创建主窗口
        _mainWindow = new MainWindow();
        _mainWindow.Show();
    }

    /// <summary>
    /// 应用程序退出
    /// </summary>
    private void Application_Exit(object sender, ExitEventArgs e)
    {
        // 清理资源
        _notifyIcon?.Dispose();
        _mutex?.ReleaseMutex();
        _mutex?.Dispose();
    }

    /// <summary>
    /// 创建系统托盘图标
    /// </summary>
    private void CreateNotifyIcon()
    {
        _notifyIcon = new NotifyIcon
        {
            Text = "历史剪贴板"
        };

        // 尝试加载图标，如果没有则创建默认图标
        try
        {
            var iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "tray-icon.ico");
            if (File.Exists(iconPath))
            {
                _notifyIcon.Icon = new Icon(iconPath);
            }
            else
            {
                // 创建一个简单的默认图标
                _notifyIcon.Icon = CreateDefaultIcon();
            }
        }
        catch
        {
            _notifyIcon.Icon = CreateDefaultIcon();
        }

        _notifyIcon.Visible = true;

        // 创建右键菜单
        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add("显示主窗口", null, (s, e) => ShowMainWindow());
        contextMenu.Items.Add("-");
        contextMenu.Items.Add("退出", null, (s, e) => ExitApplication());
        _notifyIcon.ContextMenuStrip = contextMenu;

        // 双击托盘图标显示主窗口
        _notifyIcon.DoubleClick += (s, e) => ShowMainWindow();
    }

    /// <summary>
    /// 创建默认图标
    /// </summary>
    private Icon CreateDefaultIcon()
    {
        // 创建一个 16x16 的蓝色图标
        using var bitmap = new Bitmap(16, 16);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(System.Drawing.Color.FromArgb(0, 120, 212)); // #0078D4
        graphics.DrawString("C", new Font("Arial", 10, System.Drawing.FontStyle.Bold),
            Brushes.White, 0, 0);
        return Icon.FromHandle(bitmap.GetHicon());
    }

    /// <summary>
    /// 显示主窗口
    /// </summary>
    private void ShowMainWindow()
    {
        if (_mainWindow != null)
        {
            _mainWindow.Show();
            _mainWindow.Activate();
            _mainWindow.WindowState = WindowState.Normal;
        }
    }

    /// <summary>
    /// 退出应用程序
    /// </summary>
    private void ExitApplication()
    {
        _mainWindow?.Close();
        Shutdown();
    }
}
