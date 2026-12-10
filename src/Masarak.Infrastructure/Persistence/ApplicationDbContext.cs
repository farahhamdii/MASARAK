using Masarak.Domain.Entities.Recruiters;
using Masarak.Domain.Entities.Recruiters.People;
using Masarak.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Masarak.Infrastructure.Persistence;

public class ApplicationDbContext: IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
    {
    }
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Recruiter> Recruiters => Set<Recruiter>();
    public DbSet<RecruiterRequest> RecruiterRequests => Set<RecruiterRequest>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => x.TokenHash)
                .IsUnique();

            entity.Property(x => x.TokenHash)
                .HasMaxLength(128)
                .IsRequired();

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Company>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.TaxId).HasMaxLength(20).IsRequired();
            entity.HasIndex(x => x.TaxId).IsUnique();          
            entity.Property(x => x.Industry).HasMaxLength(100);
            entity.Property(x => x.Address).HasMaxLength(300);
            entity.Property(x => x.Website).HasMaxLength(300);
            entity.Property(x => x.Description).HasMaxLength(2000);
        });

        builder.Entity<Recruiter>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.JobTitle).HasMaxLength(150).IsRequired();
            entity.HasIndex(x => x.UserId).IsUnique();         

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RecruiterRequest>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(x => x.RejectionReason).HasMaxLength(1000);
            entity.HasIndex(x => x.RecruiterId).IsUnique();    

            entity.HasOne(x => x.Recruiter)
                .WithMany()
                .HasForeignKey(x => x.RecruiterId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
