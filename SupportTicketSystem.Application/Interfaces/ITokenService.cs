using SupportTicketSystem.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Application.Interfaces
{
    public interface ITokenService
    {
        (string, DateTime) GetToken(UserDto user);
    }
}
