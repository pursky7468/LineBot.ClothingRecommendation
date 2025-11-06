namespace Domain.Enums;

/// <summary>
/// ClothingCategory 擴展方法
/// </summary>
public static class ClothingCategoryExtensions
{
    /// <summary>
    /// 判斷是否為上衣類別
    /// </summary>
    public static bool IsTop(this ClothingCategory category)
    {
        return category == ClothingCategory.Top;
    }

    /// <summary>
    /// 判斷是否為下著類別
    /// </summary>
    public static bool IsBottom(this ClothingCategory category)
    {
        return category == ClothingCategory.Bottom;
    }

    /// <summary>
    /// 判斷是否為外套類別
    /// </summary>
    public static bool IsOuterwear(this ClothingCategory category)
    {
        return category == ClothingCategory.Outerwear;
    }
}
