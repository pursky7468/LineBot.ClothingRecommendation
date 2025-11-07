using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/// <summary>
/// User Entity Configuration
/// 架構師說明：
/// - 定義 User Entity 的資料庫映射
/// - 設定主鍵、索引、欄位約束
/// - LineUserId 設為唯一索引（重要：用於快速查詢）
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // 資料表名稱
        builder.ToTable("Users");

        // 主鍵
        builder.HasKey(u => u.Id);

        // LineUserId - 唯一索引
        builder.Property(u => u.LineUserId)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(u => u.LineUserId)
            .IsUnique()
            .HasDatabaseName("IX_Users_LineUserId");

        // DisplayName
        builder.Property(u => u.DisplayName)
            .IsRequired()
            .HasMaxLength(200);

        // Location - 可選
        builder.Property(u => u.Location)
            .HasMaxLength(200);

        // 時間戳記
        builder.Property(u => u.CreatedAt)
            .IsRequired();

        builder.Property(u => u.UpdatedAt)
            .IsRequired();

        // 架構師備註：
        // - LineUserId 唯一索引確保每個 LINE 使用者只能有一個帳號
        // - DisplayName 和 Location 限制長度避免過大欄位
        // - UpdatedAt 用於 Optimistic Concurrency（未來可加上 [ConcurrencyCheck]）
    }
}
