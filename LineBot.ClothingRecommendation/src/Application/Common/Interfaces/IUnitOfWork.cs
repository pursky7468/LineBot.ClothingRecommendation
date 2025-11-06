namespace Application.Common.Interfaces;

/// <summary>
/// Unit of Work 介面
/// 架構師說明：
/// - 管理資料庫交易的一致性
/// - 確保多個 Repository 操作在同一個交易中
/// - Infrastructure 層使用 EF Core 的 DbContext 實作
/// </summary>
/// <remarks>
/// 使用情境範例：
/// <code>
/// // 在 Handler 中使用
/// public async Task Handle(CreateOrderCommand command)
/// {
///     var user = await _unitOfWork.Users.GetByIdAsync(command.UserId);
///     var order = Order.Create(user, command.Items);
///
///     await _unitOfWork.Orders.AddAsync(order);
///     await _unitOfWork.Users.UpdateAsync(user);
///
///     // 一次性提交所有變更
///     await _unitOfWork.SaveChangesAsync();
/// }
/// </code>
/// </remarks>
public interface IUnitOfWork
{
    /// <summary>
    /// 儲存所有變更至資料庫
    /// </summary>
    /// <param name="cancellationToken">取消權杖</param>
    /// <returns>受影響的資料列數</returns>
    /// <remarks>
    /// 架構師備註：
    /// - 此方法會啟動交易（如果尚未啟動）
    /// - 若發生例外，會自動 Rollback
    /// - 回傳值可用於確認是否有資料被修改
    /// </remarks>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
