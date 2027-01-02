using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Domain.Constants;
using SupportTicketSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Application.Mappings
{
    public static class MappingExtensions
    {

        public static UserDto ToDto(this User user)
        {
            var userRoles = user.UserRoles ?? new List<UserRole>();

            var roles = userRoles.Select(ur => ur.Role.Name).ToList();

            var permissions = roles.Contains(RoleNames.SuperAdmin)
                // The super admin always has every permission, even ones added later.
                ? PermissionNames.All.ToList()
                // Two roles can share a permission, so remove duplicates.
                : userRoles
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Select(rp => rp.Permission.Name)
                    .Distinct()
                    .ToList();

            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                CreatedAt = user.CreatedAt,
                ModifiedAt = user.ModifiedAt,
                Username = user.Username,
                AvatarUrl = user.AvatarUrl,
                Roles = roles,
                Permissions = permissions
            };
        }

        public static UserDto ToDto(this CreateUserDto user)
        {
            return new UserDto
            {
                Id = Guid.NewGuid(),
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Username = user.Username
            };
        }


        public static RoleDto ToDto(this Role role)
        {
            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Permissions = role.Name == RoleNames.SuperAdmin
                    ? PermissionNames.All.ToList()
                    : role.RolePermissions.Select(rp => rp.Permission.Name).ToList(),
                Assignable = role.Name != RoleNames.SuperAdmin,
            };
        }


    }
}
