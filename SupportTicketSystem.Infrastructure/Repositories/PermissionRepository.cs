using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Infrastructure.Repositories
{
    public class PermissionRepository : IPermissionRepository
    {
        private readonly SupportTicketSystemDbContext _context;

        public PermissionRepository(SupportTicketSystemDbContext context)
        {
            _context = context;
        }

        public Permission? GetPermissionByName(string name)
        {
            return _context.Permissions.SingleOrDefault(p => p.Name == name);
        }
    }

}
