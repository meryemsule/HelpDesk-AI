using ChatBotApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatBotApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<ChatHistory> ChatHistories { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = (int)RoleType.Admin,
                Name = "Admin"
            },
            new Role
            {
                Id = (int)RoleType.User,
                Name = "User"
            }
        );

        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany()
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ChatHistory>()
            .HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ChatMessage>()
            .HasOne(x => x.ChatHistory)
            .WithMany(x => x.Messages)
            .HasForeignKey(x => x.ChatHistoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}