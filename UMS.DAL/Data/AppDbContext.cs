using Microsoft.EntityFrameworkCore;
using UMS.DAL.Models;

namespace UMS.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public int CurrentTenantId { get; }

        public AppDbContext(
            DbContextOptions<AppDbContext> options,
            TenantContext tenant) : base(options)
        {
            CurrentTenantId = tenant.Id;
        }

        public DbSet<Student> students { get; set; }

        public DbSet<Parent> parents { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>()
                .HasQueryFilter(s =>
                    s.TenantId == CurrentTenantId);

            modelBuilder.Entity<Parent>()
                .HasQueryFilter(p =>
                    p.TenantId == CurrentTenantId);

            modelBuilder.Entity<Parent>()
                .HasAlternateKey(p =>
                    new { p.TenantId, p.Id });

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Parent)
                .WithMany(p => p.Students)
                .HasForeignKey(s =>
                    new { s.TenantId, s.ParentID })
                .HasPrincipalKey(p =>
                    new { p.TenantId, p.Id })
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}