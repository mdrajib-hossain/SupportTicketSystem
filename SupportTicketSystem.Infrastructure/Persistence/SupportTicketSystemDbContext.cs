using Microsoft.EntityFrameworkCore;

using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Infrastructure.Persistence
{
    public class SupportTicketSystemDbContext : DbContext
    {
        public SupportTicketSystemDbContext(DbContextOptions<SupportTicketSystemDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SupportTicketSystemDbContext).Assembly);
        }

    }

}
