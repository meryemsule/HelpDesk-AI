using ChatBotApi.DTOs;
using ChatBotApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChatBotApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _authService;

    public AuthController(IUserService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto dto)
    {
        var user = await _authService.RegisterAsync(dto);
        if (user == null) return Conflict(new { error = "Bu e-posta zaten kayıtlı." });
        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginUserDto dto)
    {
        var user = await _authService.LoginAsync(dto);

        if (user == null)
        {
            return Unauthorized("Email veya şifre hatalı.");
        }

        return Ok(user);
    }
}