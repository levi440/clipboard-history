using System.IO;
using ClipboardHistory.Data;
using ClipboardHistory.Models;

namespace ClipboardHistory.Services;

/// <summary>
/// 历史记录管理服务
/// </summary>
public class HistoryManager
{
    private readonly ClipboardRepository _repository;

    public HistoryManager()
    {
        _repository = new ClipboardRepository();
    }

    /// <summary>
    /// 获取历史记录
    /// </summary>
    public async Task<List<ClipboardItem>> GetHistoryAsync(
        Models.ContentType? contentType = null,
        int? days = null,
        string? searchText = null)
    {
        return await _repository.GetHistoryAsync(contentType, days, searchText);
    }

    /// <summary>
    /// 删除历史记录
    /// </summary>
    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }

    /// <summary>
    /// 切换置顶状态
    /// </summary>
    public async Task TogglePinAsync(int id)
    {
        await _repository.TogglePinAsync(id);
    }

    /// <summary>
    /// 将内容复制到剪贴板
    /// </summary>
    public async Task CopyToClipboardAsync(ClipboardItem item)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            if (item.ContentType == Models.ContentType.Text && !string.IsNullOrEmpty(item.ContentText))
            {
                System.Windows.Clipboard.SetText(item.ContentText);
            }
            else if (item.ContentType == Models.ContentType.Image && !string.IsNullOrEmpty(item.ContentPath))
            {
                if (File.Exists(item.ContentPath))
                {
                    var image = new System.Windows.Media.Imaging.BitmapImage(new Uri(item.ContentPath));
                    System.Windows.Clipboard.SetImage(image);
                }
            }
        });
    }
}
