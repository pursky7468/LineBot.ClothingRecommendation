using Domain.Entities;
using Domain.Enums;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

/// <summary>
/// ClothingItem Entity Configuration
/// 架構師說明：
/// - 定義 ClothingItem Entity 的資料庫映射
/// - 使用 Owned Entity 處理 TemperatureRange Value Object
/// - 使用 Value Conversion 處理 Color Value Object
/// - 設定 OwnerId 外鍵與索引
/// </summary>
public class ClothingItemConfiguration : IEntityTypeConfiguration<ClothingItem>
{
    public void Configure(EntityTypeBuilder<ClothingItem> builder)
    {
        // 資料表名稱
        builder.ToTable("ClothingItems");

        // 主鍵
        builder.HasKey(c => c.Id);

        // OwnerId - 外鍵索引
        builder.Property(c => c.OwnerId)
            .IsRequired();

        // 複合索引：OwnerId + IsActive（優化 GetActiveItemsByUserIdAsync 查詢）
        builder.HasIndex(c => new { c.OwnerId, c.IsActive })
            .HasDatabaseName("IX_ClothingItems_OwnerId_IsActive");

        // 架構師備註：未使用導覽屬性，只設定外鍵索引
        // 這符合 DDD 聚合獨立原則，避免跨聚合查詢
        // 複合索引提升 GetActiveItemsByUserIdAsync 查詢效能

        // Name
        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        // Category - Enum 儲存為字串
        builder.Property(c => c.Category)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        // IsActive
        builder.Property(c => c.IsActive)
            .IsRequired();

        // TemperatureRange - Owned Entity（複雜 VO）
        builder.OwnsOne(c => c.SuitableTemperature, tempRange =>
        {
            tempRange.Property(t => t.MinCelsius)
                .IsRequired()
                .HasColumnName("SuitableTemperatureMin");

            tempRange.Property(t => t.MaxCelsius)
                .IsRequired()
                .HasColumnName("SuitableTemperatureMax");
        });

        // Color - Value Conversion（簡單 VO）
        builder.Property(c => c.PrimaryColor)
            .IsRequired()
            .HasConversion(
                color => color.HexCode,  // 儲存到資料庫
                hexCode => Color.FromHex(hexCode)  // 從資料庫讀取
            )
            .HasColumnName("PrimaryColorHex")
            .HasMaxLength(7);  // #RRGGBB

        // 架構師備註：
        // - Owned Entity 適用於多屬性 VO（TemperatureRange 有 Min, Max）
        // - Value Conversion 適用於單屬性 VO（Color 只有 HexCode）
        // - 使用 HasColumnName 讓欄位名稱更清楚
    }
}
