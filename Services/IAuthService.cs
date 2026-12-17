using ChatBotApi.DTOs;

namespace ChatBotApi.Services;

public interface IAuthService
{
    Task<UserResponseDto> RegisterAsync(RegisterUserDto dto);
    Task<UserResponseDto?> LoginAsync(LoginUserDto dto);
}