using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Mappings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public AuthResponseDto? Login(LoginDto loginDto)
        {
            var user = _userRepository.GetUserByEmail(loginDto.Email);

            if (user is null)
            {
                return null;
            }

            var userAuthorized = _passwordHasher.VerifyPassword(user.ToDto(), loginDto.Password, user.PasswordHash);

            if (userAuthorized)
            {
                var (token, expiryTime) = _tokenService.GetToken(user.ToDto());

                return new AuthResponseDto
                {
                    AccessToken = token,
                    ExpiryAt = expiryTime,
                    UserDto = user.ToDto()
                };
            }

            return null;
        }
    }

}
