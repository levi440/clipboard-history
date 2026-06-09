using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClipboardHistory.Models;

/// <summary>
/// 剪贴板历史记录项
/// </summary>
public class ClipboardItem
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    /// <summary>
    /// 内容类型：Text 或 Image
    /// </summary>
    public ContentType ContentType { get; set; }

    /// <summary>
    /// 文字内容（文字类型时使用）
    /// </summary>
    public string? ContentText { get; set; }

    /// <summary>
    /// 图片文件路径（图片类型时使用）
    /// </summary>
    public string? ContentPath { get; set; }

    /// <summary>
    /// 预览文字（截取前 100 字符）
    /// </summary>
    public string? PreviewText { get; set; }

    /// <summary>
    /// 是否置顶
    /// </summary>
    public bool IsPinned { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新时间
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

/// <summary>
/// 内容类型枚举
/// </summary>
public enum ContentType
{
    Text,
    Image
}
