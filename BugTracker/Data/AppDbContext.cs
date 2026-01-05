using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BugTracker.Models;

namespace BugTracker.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Bug> Bugs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Additional configurations if needed
            builder.Entity<Bug>()
                .HasOne(b => b.Reporter)
                .WithMany()
                .HasForeignKey(b => b.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Bug>()
                .HasOne(b => b.Assignee)
                .WithMany()
                .HasForeignKey(b => b.AssigneeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
