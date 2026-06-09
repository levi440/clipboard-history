# 历史剪贴板软件 - 技术规范

## 技术栈选择

### 开发语言和框架
- **语言**: C# 12
- **框架**: .NET 8.0 (Windows Desktop)
- **UI框架**: WPF (Windows Presentation Foundation)
- **构建工具**: MSBuild / dotnet CLI

### 选择理由
1. **WPF 优势**:
   - 原生支持 Windows 11 风格 UI
   - 支持 Acrylic/Mica 毛玻璃效果
   - 丰富的控件库和动画支持
   - XAML 声明式 UI，易于设计
   - 成熟的 MVVM 模式支持

2. **.NET 8 优势**:
   - 长期支持版本 (LTS)
   - 性能优异
   - 单文件发布支持
   - 跨平台潜力（虽然本项目仅支持 Windows）

## 项目结构

```
历史剪贴/
├── src/
│   └── ClipboardHistory/
│       ├── ClipboardHistory.csproj    # 项目文件
│       ├── App.xaml                    # 应用入口
│       ├── App.xaml.cs
│       ├── MainWindow.xaml             # 主窗口
│       ├── MainWindow.xaml.cs
│       ├── Views/                      # 视图
│       │   ├── HistoryPanel.xaml       # 历史面板
│       │   └── SettingsWindow.xaml     # 设置窗口（后期）
│       ├── ViewModels/                 # 视图模型
│       │   ├── MainViewModel.cs
│       │   └── HistoryItemViewModel.cs
│       ├── Models/                     # 数据模型
│       │   ├── ClipboardItem.cs
│       │   └── ContentType.cs
│       ├── Services/                   # 服务层
│       │   ├── ClipboardMonitor.cs     # 剪贴板监听
│       │   ├── HistoryManager.cs       # 历史记录管理
│       │   ├── HotKeyService.cs        # 快捷键服务
│       │   └── TrayIconService.cs      # 托盘图标服务
│       ├── Data/                       # 数据层
│       │   ├── DatabaseContext.cs      # SQLite 上下文
│       │   └── Repositories/           # 仓库模式
│       │       └── ClipboardRepository.cs
│       ├── Converters/                 # 值转换器
│       │   └── ContentTypeConverter.cs
│       ├── Helpers/                    # 辅助类
│       │   ├── Win32Helper.cs          # Win32 API 调用
│       │   └── ImageHelper.cs          # 图片处理
│       ├── Resources/                  # 资源文件
│       │   ├── Styles.xaml             # 样式资源
│       │   ├── Colors.xaml             # 颜色资源
│       │   └── Icons/                  # 图标资源
│       └── Assets/                     # 静态资源
│           └── tray-icon.ico           # 托盘图标
├── docs/                               # 文档
├── dev-logs/                           # 开发日志
├── build/                              # 构建输出
└── CLAUDE.md                           # 工作指引
```

## 核心技术实现

### 1. 剪贴板监听

#### Win32 API 方式
```csharp
// 使用 AddClipboardFormatListener 监听剪贴板变化
[DllImport("user32.dll", SetLastError = true)]
[return: MarshalAs(UnmanagedType.Bool)]
private static extern bool AddClipboardFormatListener(IntPtr hwnd);

// 窗口消息处理
protected override void OnSourceInitialized(EventArgs e)
{
    base.OnSourceInitialized(e);
    var source = PresentationSource.FromVisual(this) as HwndSource;
    source.AddHook(WndProc);
    AddClipboardFormatListener(new WindowInteropHelper(this).Handle);
}

private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
{
    const int WM_CLIPBOARDUPDATE = 0x031D;
    if (msg == WM_CLIPBOARDUPDATE)
    {
        // 剪贴板内容变化，读取内容
        OnClipboardChanged();
        handled = true;
    }
    return IntPtr.Zero;
}
```

#### 内容读取
```csharp
private void OnClipboardChanged()
{
    if (Clipboard.ContainsText())
    {
        string text = Clipboard.GetText();
        // 保存文字内容
    }
    else if (Clipboard.ContainsImage())
    {
        BitmapSource image = Clipboard.GetImage();
        // 保存图片内容
    }
}
```

### 2. 全局快捷键

#### 注册全局热键
```csharp
[DllImport("user32.dll")]
private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

[DllImport("user32.dll")]
private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

// 注册 Ctrl+Shift+V
private const int HOTKEY_ID = 9000;
private const uint MOD_CTRL = 0x0002;
private const uint MOD_SHIFT = 0x0004;
private const uint VK_V = 0x56;

RegisterHotKey(handle, HOTKEY_ID, MOD_CTRL | MOD_SHIFT, VK_V);
```

### 3. 数据存储

#### SQLite 数据库
```csharp
// 使用 Entity Framework Core + SQLite
public class ClipboardHistoryContext : DbContext
{
    public DbSet<ClipboardItem> ClipboardItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=clipboard.db");
}
```

#### 数据模型
```csharp
public class ClipboardItem
{
    public int Id { get; set; }
    public ContentType ContentType { get; set; }
    public string? ContentText { get; set; }
    public string? ContentPath { get; set; }
    public string? PreviewText { get; set; }
    public bool IsPinned { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public enum ContentType
{
    Text,
    Image
}
```

### 4. 毛玻璃效果

#### WPF Acrylic 效果
```xml
<!-- 使用 WindowChrome 和自定义背景 -->
<Window x:Class="ClipboardHistory.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Background="Transparent"
        WindowStyle="None"
        AllowsTransparency="True">
    <WindowChrome.WindowChrome>
        <WindowChrome GlassFrameThickness="0"
                      ResizeBorderThickness="8"
                      CaptionHeight="32"
                      CornerRadius="8"
                      UseAeroCaptionButtons="False"/>
    </WindowChrome.WindowChrome>

    <Border CornerRadius="8"
            Background="{DynamicResource AcrylicBackground}">
        <Border.Effect>
            <BlurEffect Radius="20" RenderingBias="Quality"/>
        </Border.Effect>
        <!-- 内容 -->
    </Border>
</Window>
```

### 5. 系统托盘

#### NotifyIcon 实现
```csharp
public class TrayIconService : IDisposable
{
    private NotifyIcon _notifyIcon;

    public void Initialize()
    {
        _notifyIcon = new NotifyIcon
        {
            Icon = new Icon("Assets/tray-icon.ico"),
            Visible = true,
            Text = "历史剪贴板"
        };

        _notifyIcon.MouseClick += OnTrayIconClick;
        _notifyIcon.ContextMenuStrip = CreateContextMenu();
    }

    private ContextMenuStrip CreateContextMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("显示主窗口", null, (s, e) => ShowMainWindow());
        menu.Items.Add("退出", null, (s, e) => ExitApplication());
        return menu;
    }
}
```

## NuGet 依赖包

```xml
<ItemGroup>
    <!-- 数据库 -->
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.0" />

    <!-- MVVM 框架 -->
    <PackageReference Include="CommunityToolkit.Mvvm" Version="8.2.0" />

    <!-- 图标处理 -->
    <PackageReference Include="System.Drawing.Common" Version="8.0.0" />
</ItemGroup>
```

## 构建和发布

### 开发环境
- Visual Studio 2022 或 VS Code
- .NET 8.0 SDK
- Windows 10/11

### 发布配置
```xml
<PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
    <PublishSingleFile>true</PublishSingleFile>
    <SelfContained>true</SelfContained>
    <RuntimeIdentifier>win-x64</RuntimeIdentifier>
    <IncludeNativeLibrariesForSelfExtract>true</IncludeNativeLibrariesForSelfExtract>
</PropertyGroup>
```

### 发布命令
```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## 性能优化

### 1. 内存管理
- 图片使用缩略图显示，原图按需加载
- 历史记录分页加载（虚拟化列表）
- 及时释放不用的图片资源

### 2. 数据库优化
- 定期清理过期记录
- 索引优化（Created_at, Content_type）
- 批量操作使用事务

### 3. UI 响应
- 异步加载数据
- 使用 Dispatcher.Invoke 更新 UI
- 避免主线程阻塞

## 安全考虑

### 1. 数据安全
- 敏感内容不加密存储（本地使用）
- 图片文件使用随机命名
- 定期清理临时文件

### 2. 进程安全
- 单实例运行（Mutex 检测）
- 异常捕获和日志记录
- 优雅退出处理

## 测试策略

### 1. 单元测试
- Services 层业务逻辑测试
- Repository 层数据访问测试
- ViewModel 层逻辑测试

### 2. 集成测试
- 剪贴板监听功能测试
- 快捷键注册测试
- 数据库操作测试

### 3. UI 测试
- 手动测试各功能
- 不同分辨率适配测试
- 性能压力测试

## 后期扩展

### 1. 功能扩展
- 导出历史记录
- 多设备同步
- 自定义快捷键
- 内容编辑功能

### 2. 性能扩展
- 云存储支持
- 数据库加密
- 高级搜索算法

### 3. UI 扩展
- 深色模式
- 多语言支持
- 自定义主题
