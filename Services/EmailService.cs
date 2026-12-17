namespace ChatBotApi.Services;

public class EmailService(IConfiguration cfg, ILogger<EmailService> log)
{
    public async Task SendAsync(string to, string subject, string html)
    {
        var s = cfg.GetSection("EmailSettings");
        var msg = new MimeKit.MimeMessage();
        msg.From.Add(MimeKit.MailboxAddress.Parse(s["From"]!));
        msg.To.Add(MimeKit.MailboxAddress.Parse(to));
        msg.Subject = subject;
        msg.Body = new MimeKit.BodyBuilder { HtmlBody = html }.ToMessageBody();

        try
        {
            using var client = new MailKit.Net.Smtp.SmtpClient();
            await client.ConnectAsync(s["SmtpServer"]!, int.Parse(s["Port"]!), MailKit.Security.SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(s["Username"]!, s["Password"]!);
            await client.SendAsync(msg);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            log.LogError(ex, "E-posta gönderilemedi.");
        }
    }
}
