
using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Mappings;
using SupportTicketSystem.Domain.Constants;

namespace SupportTicketSystem.Application.Services
{
    public class RoleService : IRoleService
    {
        // Highest role first, so the page shows them in a sensible order.
        private static readonly string[] Order =
            { RoleNames.SuperAdmin, RoleNames.SupportAgent, RoleNames.Customer };

        private readonly IRoleRepository _roleRepository;

        public RoleService(
            IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public List<RoleDto> GetRoles()
        {
            return _roleRepository.GetRoles()
                .OrderBy(r =>
                {
                    var index = Array.IndexOf(Order, r.Name);
                    return index < 0 ? int.MaxValue : index; // unknown roles go last
                })
                .Select(r => r.ToDto())
                .ToList();
        }
    }
}
