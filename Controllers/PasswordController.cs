using ChatBotApi.Models;
using ChatBotApi.Repositories;
using ChatBotApi.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace ChatBotApi.Controllers;

[ApiController]
[Route("api/auth")]
public class PasswordController(IUserRepository users, EmailService email, IConfiguration config,
    IDataProtectionProvider protection) : ControllerBase
{
    private ITimeLimitedDataProtector Protector(User user) =>
        protection.CreateProtector("password-reset", user.Id.ToString(), user.Password).ToTimeLimitedDataProtector();

    [HttpPost("forgot-password")]
    public async Task<IActionResult> Forgot(ForgotRequest request)
    {
        var settings = config.GetSection("EmailSettings");
        if (string.IsNullOrWhiteSpace(settings["Password"]))
            return StatusCode(503, new { error = "E-posta gönderimi yapılandırılmadı." });

        var user = await users.GetByEmailAsync(request.Email);
        if (user != null)
        {
            var token = Protector(user).Protect("reset", TimeSpan.FromMinutes(15));
            var link = $"{settings["FrontendUrl"]}/reset-password?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(token)}";
            await email.SendAsync(user.Email, "Parola yenileme", $"<a href=\"{System.Net.WebUtility.HtmlEncode(link)}\">Parolayı yenile</a> (15 dakika geçerli)");
        }
        return Ok(new { message = "Hesap varsa e-posta adresine bir bağlantı gönderilecektir." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> Reset(ResetRequest request)
    {
        var user = await users.GetByEmailAsync(request.Email);
        var invalid = BadRequest(new { error = "Bağlantı geçersiz veya süresi dolmuş." });
        if (user == null) return invalid;
        try
        {
            if (Protector(user).Unprotect(request.Token) != "reset") return invalid;
        }
        catch (CryptographicException) { return invalid; }

        user.Password = new PasswordHasher<User>().HashPassword(user, request.NewPassword);
        await users.UpdateAsync(user);
        return Ok(new { message = "Parolanız yenilendi." });
    }
}

public record ForgotRequest([Required, EmailAddress] string Email);
public record ResetRequest([Required, EmailAddress] string Email, [Required] string Token, [Required, MinLength(6)] string NewPassword);
