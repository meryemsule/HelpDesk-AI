using ChatBotApi.Data;
using ChatBotApi.Middleware;
using ChatBotApi.Repositories;
using ChatBotApi.Services;
using ChatBotApi.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;

using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var config = builder.Configuration;
var demo = builder.Environment.IsDevelopment() && config.GetValue<bool>("LocalDemo");
var defaultConnection = demo ? @"Server=(localdb)\MSSQLLocalDB;Database=ChatBotDemo_HelpDeskAI;Trusted_Connection=True;TrustServerCertificate=True" : config.GetConnectionString("DefaultConnection");
var helpDeskConnection = demo ? @"Server=(localdb)\MSSQLLocalDB;Database=HelpDeskDemo_HelpDeskAI;Trusted_Connection=True;TrustServerCertificate=True" : config.GetConnectionString("HelpDeskConnection");
if (string.IsNullOrWhiteSpace(config["Jwt:Key"]) && builder.Environment.IsDevelopment())
    config["Jwt:Key"] = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48));
if (string.IsNullOrWhiteSpace(config["Jwt:Key"]) || string.IsNullOrWhiteSpace(defaultConnection) || string.IsNullOrWhiteSpace(helpDeskConnection))
    throw new InvalidOperationException("JWT anahtarı ve veritabanı bağlantıları gerekli.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(defaultConnection));

builder.Services.AddDbContext<HelpDeskDbContext>(options =>
    options.UseSqlServer(helpDeskConnection));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IChatHistoryRepository, ChatHistoryRepository>();
builder.Services.AddScoped<IChatHistoryService, ChatHistoryService>();

builder.Services.AddScoped<IChatMessageRepository, ChatMessageRepository>();
builder.Services.AddScoped<IChatMessageService, ChatMessageService>();

builder.Services.AddHttpClient<AiService>(client => client.Timeout = TimeSpan.FromSeconds(45));
builder.Services.AddScoped<AssistantService>();

builder.Services.AddScoped<IHelpDeskService, HelpDeskService>();

builder.Services.AddScoped<EmailService>();

// ============================================================
// QDRANT
// ============================================================

builder.Services.AddSingleton<QdrantService>();

builder.Services.AddScoped<EmbeddingService>();

builder.Services.AddScoped<FaqVectorService>();


// ============================================================
// JWT AUTHENTICATION
// ============================================================

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration["Jwt:Key"]!
                )
            ),

            ClockSkew = TimeSpan.Zero
        };

    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();


// ============================================================
// CORS
// ============================================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


// ============================================================
// FLUENT VALIDATION
// ============================================================

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddValidatorsFromAssemblyContaining<
    RegisterUserValidator
>();


// ============================================================
// OPENAPI
// ============================================================

builder.Services.AddOpenApi();

var app = builder.Build();
if (demo)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    var desk = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
    await desk.Database.EnsureCreatedAsync();
    var technical = await desk.Categories.FirstOrDefaultAsync(c => c.Name == "Teknik");
    if (technical == null)
    {
        technical = new ChatBotApi.Models.Category { Name = "Teknik", IsActive = true };
        desk.Categories.Add(technical);
        await desk.SaveChangesAsync();
    }
    config["HelpDeskCategories:Teknik"] = technical.Id.ToString();
    if (!await desk.FAQs.AnyAsync())
    {
        desk.FAQs.Add(new ChatBotApi.Models.FAQ {
            CategoryId = technical.Id, IsActive = true, Created = DateTime.UtcNow, CreatedBy = "Demo",
            Question = "Şifremi nasıl yenilerim?",
            Answer = "Giriş ekranında Şifremi unuttum bağlantısını seçin. E-posta gönderimi için SMTP ayarı gerekir."
        });
        await desk.SaveChangesAsync();
    }
}
using (var scope = app.Services.CreateScope())
{
    await DbSeeder.SeedAdminAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), config);
    if (config.GetValue<bool>("Qdrant:Enabled") && config.GetValue<bool>("Qdrant:IndexOnStartup"))
        await scope.ServiceProvider.GetRequiredService<FaqVectorService>().IndexAsync(null, CancellationToken.None);
}

app.UseCors("Angular");

app.UseAuthentication();

app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();
var browser = Path.Combine(app.Environment.ContentRootPath, "dist", "chat-bot-ui", "browser");
if (app.Environment.IsDevelopment() && File.Exists(Path.Combine(browser, "index.csr.html")))
{
    var files = new StaticFileOptions {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(browser)
    };
    app.UseStaticFiles(files);
    app.MapFallbackToFile("/{*path:nonfile}", "index.csr.html", files);
}
app.Run();
