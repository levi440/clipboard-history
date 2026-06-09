using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ClipboardHistory.Models;
using MessageBox = System.Windows.MessageBox;

namespace ClipboardHistory.ViewModels;

/// <summary>
/// 剪贴板项视图模型
/// </summary>
public partial class ClipboardItemViewModel : ObservableObject
{
    private readonly MainViewModel _mainViewModel;

    public ClipboardItem Model { get; }

    public int Id => Model.Id;

    [ObservableProperty]
    private bool _isPinned;

    public ContentType ContentType => Model.ContentType;

    public string? ContentText => Model.ContentText;

    public string? ContentPath => Model.ContentPath;

    public string? PreviewText => Model.PreviewText;

    public string CreatedAtDisplay => Model.CreatedAt.ToString("MM-dd HH:mm");

    public string ContentTypeDisplay => Model.ContentType == ContentType.Text ? "文字" : "图片";

    public Visibility IsTextVisible => Model.ContentType == ContentType.Text ? Visibility.Visible : Visibility.Collapsed;

    public Visibility IsImageVisible => Model.ContentType == ContentType.Image ? Visibility.Visible : Visibility.Collapsed;

    public Visibility IsPinVisible => IsPinned ? Visibility.Visible : Visibility.Collapsed;

    public ClipboardItemViewModel(ClipboardItem model, MainViewModel mainViewModel)
    {
        Model = model;
        _mainViewModel = mainViewModel;
        IsPinned = model.IsPinned;
    }

    /// <summary>
    /// 复制到剪贴板
    /// </summary>
    [RelayCommand]
    private async Task CopyAsync()
    {
        await _mainViewModel.CopyToClipboardAsync(this);
    }

    /// <summary>
    /// 删除
    /// </summary>
    [RelayCommand]
    private async Task DeleteAsync()
    {
        var result = MessageBox.Show("确定要删除这条记录吗？", "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            await _mainViewModel.DeleteItemAsync(this);
        }
    }

    /// <summary>
    /// 切换置顶
    /// </summary>
    [RelayCommand]
    private async Task TogglePinAsync()
    {
        await _mainViewModel.TogglePinAsync(this);
    }
}
