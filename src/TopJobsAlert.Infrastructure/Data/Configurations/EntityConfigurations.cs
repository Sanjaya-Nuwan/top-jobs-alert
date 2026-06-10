using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TopJobsAlert.Domain.Entities;

namespace TopJobsAlert.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Email).HasMaxLength(256).IsRequired();
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u => u.PasswordHash).HasMaxLength(512).IsRequired();
        builder.Property(u => u.FullName).HasMaxLength(100).IsRequired();

        builder.HasMany(u => u.RefreshTokens)
            .WithOne(rt => rt.User)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(u => u.Triggers)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(rt => rt.Id);
        builder.Property(rt => rt.Token).HasMaxLength(512).IsRequired();
        builder.HasIndex(rt => rt.Token);
    }
}

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Slug).HasMaxLength(50).IsRequired();
        builder.HasIndex(c => c.Slug).IsUnique();
    }
}

public class FilterConfiguration : IEntityTypeConfiguration<Filter>
{
    public void Configure(EntityTypeBuilder<Filter> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Name).HasMaxLength(100).IsRequired();
        builder.Property(f => f.Slug).HasMaxLength(50).IsRequired();
        builder.HasIndex(f => f.Slug).IsUnique();
    }
}

public class UserTriggerConfiguration : IEntityTypeConfiguration<UserTrigger>
{
    public void Configure(EntityTypeBuilder<UserTrigger> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).HasMaxLength(100).IsRequired();
        builder.Property(t => t.CronExpression).HasMaxLength(50).IsRequired();

        builder.HasMany(t => t.Categories)
            .WithMany(c => c.Triggers)
            .UsingEntity("TriggerCategories");

        builder.HasMany(t => t.Filters)
            .WithMany(f => f.Triggers)
            .UsingEntity("TriggerFilters");

        builder.HasMany(t => t.ScrapedJobs)
            .WithOne(j => j.Trigger)
            .HasForeignKey(j => j.TriggerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ScrapedJobConfiguration : IEntityTypeConfiguration<ScrapedJob>
{
    public void Configure(EntityTypeBuilder<ScrapedJob> builder)
    {
        builder.HasKey(j => j.Id);
        builder.Property(j => j.JobTitle).HasMaxLength(300).IsRequired();
        builder.Property(j => j.Company).HasMaxLength(200).IsRequired();
        builder.Property(j => j.JobUrl).HasMaxLength(500).IsRequired();
        builder.HasIndex(j => j.JobUrl);
        builder.Property(j => j.ClosingDate).HasMaxLength(50);
    }
}
