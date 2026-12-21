using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        public Ticket(Guid id) : base(id)
        {
        }
    }
}
