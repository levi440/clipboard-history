using System.IO;
using Microsoft.EntityFrameworkCore;
using ClipboardHistory.Models;

namespace ClipboardHistory.Data;

/// <summary>
/// SQLite 数据库上下文
/// </summary>
public class ClipboardHistoryContext : DbContext
{
    public DbSet<ClipboardItem> ClipboardItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "clipboard.db");
        var dir = Path.GetDirectoryName(dbPath);
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir!);

        options.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClipboardItem>(entity =>
        {
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.ContentType);
            entity.HasIndex(e => e.IsPinned);
        });
    }
}
