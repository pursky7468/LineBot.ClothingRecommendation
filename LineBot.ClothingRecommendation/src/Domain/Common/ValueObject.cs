namespace Domain.Common;

/// <summary>
/// 值物件基礎類別
/// 用途：提供值相等性比較的基礎實作
/// 原則：值物件是不可變的，相等性基於內容而非引用
/// </summary>
public abstract class ValueObject
{
    /// <summary>
    /// 取得用於相等性比較的元件
    /// 子類別必須實作此方法，返回所有需要比較的屬性
    /// </summary>
    protected abstract IEnumerable<object> GetEqualityComponents();

    /// <summary>
    /// 判斷兩個值物件是否相等
    /// </summary>
    public override bool Equals(object? obj)
    {
        // 如果對方是 null，或型別不同，則不相等
        if (obj == null || obj.GetType() != GetType())
        {
            return false;
        }

        // 將對方轉型為 ValueObject
        var other = (ValueObject)obj;

        // 比較雙方的所有屬性是否完全相同（順序和值都要一致）
        return GetEqualityComponents()
            .SequenceEqual(other.GetEqualityComponents());
    }

    /// <summary>
    /// 取得雜湊碼（用於 Dictionary、HashSet 等集合）
    /// </summary>
    public override int GetHashCode()
    {
        // 將所有屬性的 HashCode 組合起來
        // 使用 XOR (^) 運算子組合多個 HashCode
        return GetEqualityComponents()
            .Select(x => x?.GetHashCode() ?? 0)  // 處理 null 的情況
            .Aggregate((x, y) => x ^ y);          // 用 XOR 組合
    }

    /// <summary>
    /// == 運算子多載（讓我們可以用 == 比較值物件）
    /// </summary>
    public static bool operator ==(ValueObject? left, ValueObject? right)
    {
        // 特別處理 null 的情況
        if (left is null && right is null)
            return true;  // 兩個都是 null，視為相等

        if (left is null || right is null)
            return false;  // 只有一個是 null，不相等

        return left.Equals(right);
    }

    /// <summary>
    /// != 運算子多載
    /// </summary>
    public static bool operator !=(ValueObject? left, ValueObject? right)
    {
        return !(left == right);
    }
}