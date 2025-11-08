using Application.Common.Interfaces;
using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.UseCases.RegisterUser;

/// <summary>
/// 註冊使用者 Handler
/// 架構師說明：
/// - 如果使用者已存在（根據 LineUserId），則更新其資料
/// - 如果使用者不存在，則建立新使用者
/// - 回傳 IsNewUser 標記供 Presentation Layer 判斷是否需要顯示歡迎訊息
/// </summary>
public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, RegisterUserResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUserHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<RegisterUserResult> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        // 1. 檢查使用者是否已存在
        var existingUser = await _userRepository.GetByLineUserIdAsync(
            request.LineUserId,
            cancellationToken);

        User user;
        bool isNewUser;

        if (existingUser == null)
        {
            // 2. 建立新使用者
            user = User.Create(
                request.LineUserId,
                request.DisplayName,
                request.Location ?? "");

            await _userRepository.AddAsync(user, cancellationToken);
            isNewUser = true;
        }
        else
        {
            // 3. 更新現有使用者
            user = existingUser;
            user.UpdateDisplayName(request.DisplayName);

            if (request.Location != null)
            {
                user.UpdateLocation(request.Location);
            }

            await _userRepository.UpdateAsync(user, cancellationToken);
            isNewUser = false;
        }

        // 4. 儲存變更
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 5. 回傳結果
        return RegisterUserResult.FromDomain(user, isNewUser);
    }
}
