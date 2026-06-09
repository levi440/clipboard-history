using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ClipboardHistory.Models;
using ClipboardHistory.Services;
using Application = System.Windows.Application;

namespace ClipboardHistory.ViewModels;

/// <summary>
/// 主窗口视图模型
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly HistoryManager _historyManager;

    [ObservableProperty]
    private ObservableCollection<ClipboardItemViewModel> _historyItems = new();

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private int _selectedTab = 0; // 0=全部, 1=文字, 2=图片

    [ObservableProperty]
    private int _selectedTimeFilter = 0; // 0=全部, 1=1天, 2=3天, 3=5天, 4=10天

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _statusText = "就绪";

    public MainViewModel()
    {
        _historyManager = new HistoryManager();
    }

    /// <summary>
    /// 加载历史记录
    /// </summary>
    [RelayCommand]
    public async Task LoadHistoryAsync()
    {
        IsLoading = true;
        StatusText = "加载中...";

        try
        {
            ContentType? contentType = SelectedTab switch
            {
                1 => ContentType.Text,
                2 => ContentType.Image,
                _ => null
            };

            int? days = SelectedTimeFilter switch
            {
                1 => 1,
                2 => 3,
                3 => 5,
                4 => 10,
                _ => null
            };

            var items = await _historyManager.GetHistoryAsync(contentType, days, SearchText);

            HistoryItems.Clear();
            foreach (var item in items)
            {
                HistoryItems.Add(new ClipboardItemViewModel(item, this));
            }

            StatusText = $"共 {HistoryItems.Count} 条记录";
        }
        catch (Exception ex)
        {
            StatusText = $"加载失败: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// 添加新的剪贴板项
    /// </summary>
    public void AddNewItem(ClipboardItem item)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            var viewModel = new ClipboardItemViewModel(item, this);
            HistoryItems.Insert(0, viewModel);
            StatusText = $"共 {HistoryItems.Count} 条记录";
        });
    }

    /// <summary>
    /// 删除项目
    /// </summary>
    public async Task DeleteItemAsync(ClipboardItemViewModel item)
    {
        await _historyManager.DeleteAsync(item.Id);
        HistoryItems.Remove(item);
        StatusText = $"共 {HistoryItems.Count} 条记录";
    }

    /// <summary>
    /// 切换置顶状态
    /// </summary>
    public async Task TogglePinAsync(ClipboardItemViewModel item)
    {
        await _historyManager.TogglePinAsync(item.Id);
        item.IsPinned = !item.IsPinned;
        await LoadHistoryAsync(); // 重新排序
    }

    /// <summary>
    /// 复制到剪贴板
    /// </summary>
    public async Task CopyToClipboardAsync(ClipboardItemViewModel item)
    {
        await _historyManager.CopyToClipboardAsync(item.Model);
        StatusText = "已复制到剪贴板";
    }

    /// <summary>
    /// 搜索
    /// </summary>
    [RelayCommand]
    private async Task SearchAsync()
    {
        await LoadHistoryAsync();
    }

    /// <summary>
    /// Tab 切换
    /// </summary>
    [RelayCommand]
    private async Task SwitchTabAsync(string tabIndex)
    {
        if (int.TryParse(tabIndex, out int tab))
        {
            SelectedTab = tab;
            await LoadHistoryAsync();
        }
    }

    /// <summary>
    /// 时间筛选切换
    /// </summary>
    [RelayCommand]
    private async Task SwitchTimeFilterAsync(string filterIndex)
    {
        if (int.TryParse(filterIndex, out int filter))
        {
            SelectedTimeFilter = filter;
            await LoadHistoryAsync();
        }
    }
}
