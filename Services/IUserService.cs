using ChatBotApi.DTOs;

namespace ChatBotApi.Services;

public interface IUserService
{
    Task<UserResponseDto?> RegisterAsync(RegisterUserDto dto);
    Task<UserResponseDto?> LoginAsync(LoginUserDto dto);
    Task<List<UserResponseDto>> GetUsersAsync();
    Task<(UserResponseDto? User, string? Error)> UpdateAsync(
    int id,
    UpdateUserDto dto,
    int currentUserId,
    string currentUserRole
     );
    Task<bool> DeleteAsync(int id);
}