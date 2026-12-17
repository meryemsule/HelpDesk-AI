using ChatBotApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChatBotApi.Data;

public class HelpDeskDbContext : DbContext
{
    public HelpDeskDbContext(
        DbContextOptions<HelpDeskDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<FAQ> FAQs { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>()
            .ToTable("Category");

        modelBuilder.Entity<FAQ>()
            .ToTable("FAQ");
    }
}