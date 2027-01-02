
using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly SupportTicketSystemDbContext _context;

        public RoleRepository(
            SupportTicketSystemDbContext context)
        {
            _context = context;
        }

        public void AddRolePermission(RolePermission rolePermission)
        {
            _context.RolePermissions.Add(rolePermission);
            _context.SaveChanges();
        }

        public Role? GetRoleByName(string name)
        {
            return _context.Roles
                .Include(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
                .SingleOrDefault(r => r.Name == name);
        }

        public List<Role> GetRoles()
        {
            return _context.Roles
                .Include(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
                .AsNoTracking()
                .ToList();
        }
    }

}
