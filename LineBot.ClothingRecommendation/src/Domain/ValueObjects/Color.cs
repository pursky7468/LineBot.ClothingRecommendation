using Domain.Common;
using Domain.Exceptions;

namespace Domain.ValueObjects;

/// <summary>
/// 顏色值物件
/// </summary>
public class Color : ValueObject
{
    /// <summary>
    /// 十六進位顏色碼（例如：#FF5733）
    /// </summary>
    public string HexCode { get; }

    private Color(string hexCode)
    {
        HexCode = hexCode;
    }

    /// <summary>
    /// 從十六進位顏色碼創建 Color
    /// </summary>
    /// <param name="hexCode">十六進位顏色碼（需包含 #）</param>
    public static Color FromHex(string hexCode)
    {
        if (string.IsNullOrWhiteSpace(hexCode))
            throw new DomainException("顏色碼不可為空", "COLOR_EMPTY");

        // 基本格式驗證：# + 6 個字元
        if (!hexCode.StartsWith("#") || hexCode.Length != 7)
            throw new DomainException("顏色碼格式無效，應為 #RRGGBB 格式", "COLOR_INVALID_FORMAT");

        // 驗證是否為有效的十六進位字元
        var hexDigits = hexCode.Substring(1);
        if (!System.Text.RegularExpressions.Regex.IsMatch(hexDigits, "^[0-9A-Fa-f]{6}$"))
            throw new DomainException("顏色碼包含無效字元", "COLOR_INVALID_CHARACTERS");

        return new Color(hexCode.ToUpper());
    }

    /// <summary>
    /// 預定義顏色：白色
    /// </summary>
    public static Color White => FromHex("#FFFFFF");

    /// <summary>
    /// 預定義顏色：黑色
    /// </summary>
    public static Color Black => FromHex("#000000");

    /// <summary>
    /// 預定義顏色：藍色
    /// </summary>
    public static Color Blue => FromHex("#0000FF");

    /// <summary>
    /// 預定義顏色：紅色
    /// </summary>
    public static Color Red => FromHex("#FF0000");

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return HexCode;
    }
}
