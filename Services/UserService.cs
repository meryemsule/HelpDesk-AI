using ChatBotApi.DTOs;
using ChatBotApi.Models;
using ChatBotApi.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ChatBotApi.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

    public UserService(
        IUserRepository userRepository,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<UserResponseDto?> RegisterAsync(RegisterUserDto dto)
    {
        var existingUser = await _userRepository.GetByEmailAsync(dto.Email);

        if (existingUser != null)
        {
            return null;
        }

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Password = _passwordHasher.HashPassword(null!, dto.Password),
            RoleId = (int)RoleType.User
        };

        var createdUser = await _userRepository.CreateAsync(user);

        return new UserResponseDto
        {
            Id = createdUser.Id,
            FirstName = createdUser.FirstName,
            LastName = createdUser.LastName,
            Email = createdUser.Email
        };
    }

    public async Task<UserResponseDto?> LoginAsync(LoginUserDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);

        if (user == null)
        {
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.Password,
            dto.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        var token = _tokenService.CreateToken(
            user.Id,
            user.Email,
            user.Role.Name
        );

        return new UserResponseDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role.Name,
            Token = token
        };
    }

    public async Task<List<UserResponseDto>> GetUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();

        return users.Select(user => new UserResponseDto
        {
            Id = user.Id,
            Role = user.Role.Name,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email
        }).ToList();
    }

    public async Task<(UserResponseDto? User, string? Error)> UpdateAsync(
     int id,
     UpdateUserDto dto,
     int currentUserId,
     string currentUserRole)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            return (null, "Kullanıcı bulunamadı.");
        }

        if (currentUserRole != "Admin" && user.Id != currentUserId)
        {
            return (null, "Bu kullanıcıyı güncelleme yetkiniz yok.");
        }

        var existingUser = await _userRepository.GetByEmailAsync(dto.Email);

        if (existingUser != null && existingUser.Id != user.Id)
        {
            return (null, "Bu email adresi başka bir kullanıcı tarafından kullanılıyor.");
        }

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.Email = dto.Email;

        var updatedUser = await _userRepository.UpdateAsync(user);

        return (
            new UserResponseDto
            {
                Id = updatedUser.Id,
                FirstName = updatedUser.FirstName,
                LastName = updatedUser.LastName,
                Email = updatedUser.Email
            },
            null
        );
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            return false;
        }

        return await _userRepository.DeleteAsync(user);
    }
}