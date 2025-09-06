using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RegistrationPlatform.Core.EFModels;

namespace RegistrationPlatform.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        // Add your tables
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Business> Businesses { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Schedule> Schedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Course -> Schedules (Restrict to avoid cycle)
            modelBuilder.Entity<Course>()
                .HasMany(c => c.Schedules)
                .WithOne(s => s.Course)
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent accidental cascade delete

            // Registration -> Course (Cascade is safe here)
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Course)
                .WithMany(c => c.Registrations)
                .HasForeignKey(r => r.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Registration -> Schedule (Restrict to avoid cycle)
            modelBuilder.Entity<Registration>()
            .HasOne(r => r.Schedule)
            .WithMany()
            .HasForeignKey(r => r.ScheduleId)
            .OnDelete(DeleteBehavior.Restrict);

            // Registration -> Business (Restrict to avoid cycle)
            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Business)
                .WithMany(b => b.Registrations)
                .HasForeignKey(r => r.BusinessId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
