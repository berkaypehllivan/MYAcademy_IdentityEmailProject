using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MYAcademy_IdentityEmailProject.Entities;

namespace MYAcademy_IdentityEmailProject.Context;

public class EmailContext : IdentityDbContext<AppUser>
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;initial catalog=IdentityEmailDbNight;integrated security=true;trust server certificate=true");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Message>(b =>
        {
            b.HasKey(m => m.Id);
            b.Property(m => m.Id).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<MessageUserState>(b =>
        {
            b.HasKey(s => s.Id);

            b.HasIndex(s => new { s.MessageId, s.AppUserId }).IsUnique();

            b.HasOne(s => s.Message)
            .WithMany(m => m.UserStates)
            .HasForeignKey(s => s.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(s => s.AppUser)
            .WithMany()
            .HasForeignKey(s => s.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MessageCategory>(b =>
        {
            b.HasKey(mc => new { mc.MessageId, mc.CategoryId });

            b.HasOne(mc => mc.Message)
            .WithMany(m => m.MessageCategories)
            .HasForeignKey(mc => mc.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(mc => mc.Category)
            .WithMany(c => c.MessageCategories)
            .HasForeignKey(mc => mc.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tag>(b =>
        {
            b.HasKey(t => t.TagId);
            b.HasIndex(t => new { t.AppUserId, t.TagName }).IsUnique();

            b.HasOne(t => t.AppUser)
            .WithMany()
            .HasForeignKey(t => t.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MessageTag>(b =>
        {
            b.HasKey(mt => new { mt.MessageId, mt.TagId });

            b.HasOne(mt => mt.Message)
                .WithMany(m => m.MessageTags)
                .HasForeignKey(mt => mt.MessageId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(mt => mt.Tag)
                .WithMany(t => t.MessageTags)
                .HasForeignKey(mt => mt.TagId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<MessageUserState> MessageUserStates { get; set; }
    public DbSet<MessageCategory> MessageCategories { get; set; }
    public DbSet<MessageTag> MessageTags { get; set; }
}
