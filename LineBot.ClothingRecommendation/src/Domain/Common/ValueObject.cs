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
    /// 使用標準的 hash combining 算法（類似 Java 的 hashCode）
    /// </summary>
    public override int GetHashCode()
    {
        unchecked  // 允許整數溢位（對 hash code 來說這是可接受的）
        {
            // 使用質數 17 作為初始值，31 作為乘數（標準做法）
            // 這樣可以：
            // 1. 避免 XOR 的對稱性問題（a^b == b^a）
            // 2. 避免相同值抵消的問題（a^a == 0）
            // 3. 確保順序影響 hash code（hash(a,b) != hash(b,a)）
            return GetEqualityComponents()
                .Select(x => x?.GetHashCode() ?? 0)
                .Aggregate(17, (hash, value) => hash * 31 + value);
        }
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