using ChatBotApi.DTOs;
using ChatBotApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Profile([FromServices] Repositories.IUserRepository users)
    {
        var id = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var user = await users.GetByIdAsync(id);
        return user == null ? NotFound() : Ok(new {
            user.Id, user.FirstName, user.LastName, user.Email, role = user.Role.Name
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("users")]
    public async Task<IActionResult> Create(RegisterUserDto dto)
    {
        var user = await _userService.RegisterAsync(dto);
        return user == null ? Conflict(new { error = "Bu e-posta zaten kayıtlı." }) : Ok(user);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("logs")]
    [ResponseCache(NoStore = true)]
    public IActionResult Logs([FromServices] Middleware.ActivityLog activity) => Ok(activity.Recent());

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto dto)
    {
        var user = await _userService.RegisterAsync(dto);

        if (user == null)
        {
            return BadRequest("Bu email adresi zaten kayıtlı.");
        }

        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginUserDto dto)
    {
        var user = await _userService.LoginAsync(dto);

        if (user == null)
        {
            return Unauthorized("Email veya şifre hatalı.");
        }

        return Ok(user);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _userService.GetUsersAsync();

        return Ok(users);
    }

    [Authorize]
    [HttpPut("users/{id}")]
    public async Task<IActionResult> Update(int id, UpdateUserDto dto)
    {
        var currentUserId = int.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        );

        var currentUserRole = User.FindFirst(
            System.Security.Claims.ClaimTypes.Role
        )?.Value;

        var result = await _userService.UpdateAsync(
            id,
            dto,
            currentUserId,
            currentUserRole!
        );

        if (result.User == null)
        {
            if (result.Error == "Bu email adresi başka bir kullanıcı tarafından kullanılıyor.")
            {
                return BadRequest(result.Error);
            }

            if (result.Error == "Bu kullanıcıyı güncelleme yetkiniz yok.")
            {
                return Forbid();
            }

            return NotFound(result.Error);
        }

        return Ok(result.User);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("users/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _userService.DeleteAsync(id);

        if (!result)
        {
            return NotFound("Kullanıcı bulunamadı.");
        }

        return Ok("Kullanıcı başarıyla silindi.");
    }
}