using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace ClipboardHistory.Services;

/// <summary>
/// 全局快捷键服务
/// </summary>
public class HotKeyService : IDisposable
{
    private IntPtr _hwnd;
    private const int HOTKEY_ID = 9000;

    // Win32 API
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    // 修饰键
    private const uint MOD_CTRL = 0x0002;
    private const uint MOD_SHIFT = 0x0004;

    // 虚拟键码
    private const uint VK_V = 0x56;

    private const int WM_HOTKEY = 0x0312;

    public event Action? OnHotKeyPressed;

    /// <summary>
    /// 注册全局快捷键 Ctrl+Shift+V
    /// </summary>
    public void Register(System.Windows.Window window)
    {
        var helper = new WindowInteropHelper(window);
        _hwnd = helper.Handle;

        var source = HwndSource.FromHwnd(_hwnd);
        source?.AddHook(WndProc);

        RegisterHotKey(_hwnd, HOTKEY_ID, MOD_CTRL | MOD_SHIFT, VK_V);
    }

    /// <summary>
    /// 注销全局快捷键
    /// </summary>
    public void Unregister()
    {
        UnregisterHotKey(_hwnd, HOTKEY_ID);
    }

    /// <summary>
    /// 处理窗口消息
    /// </summary>
    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
        {
            OnHotKeyPressed?.Invoke();
            handled = true;
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        Unregister();
    }
}
