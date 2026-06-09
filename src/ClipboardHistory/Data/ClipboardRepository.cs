using System.IO;
using Microsoft.EntityFrameworkCore;
using ClipboardHistory.Models;

namespace ClipboardHistory.Data;

/// <summary>
/// 剪贴板数据仓库
/// </summary>
public class ClipboardRepository
{
    private readonly ClipboardHistoryContext _context;

    public ClipboardRepository()
    {
        _context = new ClipboardHistoryContext();
        _context.Database.EnsureCreated();
    }

    /// <summary>
    /// 添加新的剪贴板项
    /// </summary>
    public async Task<ClipboardItem> AddAsync(ClipboardItem item)
    {
        _context.ClipboardItems.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    /// <summary>
    /// 删除剪贴板项
    /// </summary>
    public async Task DeleteAsync(int id)
    {
        var item = await _context.ClipboardItems.FindAsync(id);
        if (item != null)
        {
            // 如果是图片类型，删除对应的文件
            if (item.ContentType == ContentType.Image && !string.IsNullOrEmpty(item.ContentPath))
            {
                try
                {
                    if (File.Exists(item.ContentPath))
                        File.Delete(item.ContentPath);
                }
                catch { /* 忽略文件删除错误 */ }
            }

            _context.ClipboardItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// 切换置顶状态
    /// </summary>
    public async Task TogglePinAsync(int id)
    {
        var item = await _context.ClipboardItems.FindAsync(id);
        if (item != null)
        {
            item.IsPinned = !item.IsPinned;
            item.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// 获取历史记录（支持筛选和搜索）
    /// </summary>
    public async Task<List<ClipboardItem>> GetHistoryAsync(
        Models.ContentType? contentType = null,
        int? days = null,
        string? searchText = null)
    {
        var query = _context.ClipboardItems.AsQueryable();

        // 按内容类型筛选
        if (contentType.HasValue)
            query = query.Where(x => x.ContentType == contentType.Value);

        // 按时间筛选
        if (days.HasValue)
        {
            var cutoff = DateTime.Now.AddDays(-days.Value);
            query = query.Where(x => x.CreatedAt >= cutoff);
        }

        // 按搜索文字筛选
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var search = searchText.Trim().ToLower();
            query = query.Where(x => x.PreviewText != null && x.PreviewText.ToLower().Contains(search));
        }

        // 排序：置顶优先，然后按时间倒序
        return await query
            .OrderByDescending(x => x.IsPinned)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// 清理过期记录
    /// </summary>
    public async Task CleanupExpiredAsync(int days = 10)
    {
        var cutoff = DateTime.Now.AddDays(-days);
        var expired = await _context.ClipboardItems
            .Where(x => !x.IsPinned && x.CreatedAt < cutoff)
            .ToListAsync();

        foreach (var item in expired)
        {
            // 删除图片文件
            if (item.ContentType == ContentType.Image && !string.IsNullOrEmpty(item.ContentPath))
            {
                try
                {
                    if (File.Exists(item.ContentPath))
                        File.Delete(item.ContentPath);
                }
                catch { /* 忽略文件删除错误 */ }
            }
        }

        _context.ClipboardItems.RemoveRange(expired);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// 检查内容是否已存在（避免重复记录）
    /// </summary>
    public async Task<bool> ExistsAsync(string? text = null, string? imagePath = null)
    {
        if (!string.IsNullOrEmpty(text))
            return await _context.ClipboardItems.AnyAsync(x => x.ContentText == text);

        if (!string.IsNullOrEmpty(imagePath))
            return await _context.ClipboardItems.AnyAsync(x => x.ContentPath == imagePath);

        return false;
    }
}
