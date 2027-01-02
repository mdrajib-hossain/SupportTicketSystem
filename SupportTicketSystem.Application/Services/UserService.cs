using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Mappings;
using SupportTicketSystem.Domain.Constants;
using SupportTicketSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
       
        private readonly IPasswordHasher _passwordHasher;
        private readonly IRoleRepository _roleRepository;

        public UserService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IRoleRepository roleRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _roleRepository = roleRepository;
        }

        public UserDto? CreateUser(CreateUserDto createUserDto)
        {
            if (string.IsNullOrWhiteSpace(createUserDto.FirstName) ||
               string.IsNullOrWhiteSpace(createUserDto.LastName) ||
               string.IsNullOrWhiteSpace(createUserDto.Email))
            {
                return null;
            }

            var existingUser = _userRepository.GetUserByEmail(createUserDto.Email);

            if (existingUser != null)
            {
                return null;
            }

            var user = new User()
            {
                FirstName = createUserDto.FirstName.Trim(),
                LastName = createUserDto.LastName.Trim(),
                Email = createUserDto.Email.Trim(),
                Username = createUserDto.Username.Trim(),
                PasswordHash = _passwordHasher.Hash(createUserDto.ToDto(), createUserDto.Password),
            };

            var userRole = _roleRepository.GetRoleByName(RoleNames.Customer)
                    ?? throw new InvalidOperationException($"The '{RoleNames.Customer}' role is missing. Did you run the migration?");

            user.UserRoles.Add(new UserRole(Guid.NewGuid()) { Role = userRole });

            var createdUser = _userRepository.AddUser(user);

            return createdUser.ToDto();
        }

        public bool DeleteUser(Guid id)
        {
            var user = _userRepository.GetUserById(id);

            if (user == null)
            {
                return false;
            }

          
            return _userRepository.DeleteUser(user);
        }

        public UserDto? GetUserById(Guid id)
        {
            var user = _userRepository.GetUserById(id);

            return user?.ToDto();
        }

        public List<UserDto> GetUsers()
        {
            return _userRepository.GetUsers()
                .OrderBy(u => u.CreatedAt)
                .Select(u => u.ToDto())
                .ToList();
        }

        public UserDto? UpdateUser(Guid id, UpdateUserDto updateUserDto)
        {
            var user = _userRepository.GetUserById(id);

            if (user == null)
            {
                return null;
            }

            user.FirstName = updateUserDto.FirstName.Trim();
            user.LastName = updateUserDto.LastName.Trim();
            user.Username = updateUserDto.Username.Trim();
            user.AvatarUrl = updateUserDto.AvatarUrl?.Trim();
            user.MarkAsModified();

            _userRepository.UpdateUser(user);

            return user.ToDto();
        }

        public UserDto? UpdateUserPhoneNumber(Guid id, string phoneNumber)
        {
            var user = _userRepository.GetUserById(id);

            if (user == null)
            {
                return null;
            }

            user.PhoneNumber = phoneNumber.Trim();
            user.MarkAsModified();

            _userRepository.UpdateUser(user);

            return user.ToDto();
        }

        public SetRolesResult SetRoles(Guid actorId, bool actorIsSuperAdmin, Guid userId, List<string> roleNames)
        {
            // Rule 1
            if (actorId == userId)
            {
                return SetRolesResult.NotAllowed("You can't change your own roles.");
            }

            var user = _userRepository.GetUserById(userId);
            if (user is null)
            {
                return SetRolesResult.NotFound();
            }

            var current = user.UserRoles.Select(ur => ur.Role.Name).ToHashSet();

            // Rule 2
            if (current.Contains(RoleNames.SuperAdmin))
            {
                return SetRolesResult.NotAllowed("The super admin's roles are set in configuration.");
            }

            // Rule 4: editing an admin
            if (current.Contains(RoleNames.SupportAgent) && !actorIsSuperAdmin)
            {
                return SetRolesResult.NotAllowed("Only the super admin can change an admin's roles.");
            }

            // Match names case-insensitively, then use the stored spelling.
            var rolesByName = _roleRepository.GetRoles().ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);

            var requested = roleNames
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Append(RoleNames.Customer) // Rule 5
                .ToList();

            var unknown = requested.FirstOrDefault(name => !rolesByName.ContainsKey(name));
            if (unknown is not null)
            {
                return SetRolesResult.Invalid($"Unknown role '{unknown}'.");
            }

            var wanted = requested.Select(name => rolesByName[name].Name).ToHashSet();

            // Rule 3
            if (wanted.Contains(RoleNames.SuperAdmin))
            {
                return SetRolesResult.NotAllowed("The SuperAdmin role is set in configuration only.");
            }

            // Rule 4: granting Admin
            if (wanted.Contains(RoleNames.SupportAgent) && !actorIsSuperAdmin)
            {
                return SetRolesResult.NotAllowed("Only the super admin can grant the SupportAgent role.");
            }

            foreach (var userRole in user.UserRoles.Where(ur => !wanted.Contains(ur.Role.Name)).ToList())
            {
                _userRepository.RemoveUserRole(userRole);
            }

            foreach (var name in wanted.Where(name => !current.Contains(name)))
            {
                _userRepository.AddUserRole(new UserRole(Guid.NewGuid()) { UserId = user.Id, RoleId = rolesByName[name].Id });
            }

            // Reload, so the DTO has every role and permission name.
            return SetRolesResult.Ok(_userRepository.GetUserById(userId)!.ToDto());
        }
    }
}
