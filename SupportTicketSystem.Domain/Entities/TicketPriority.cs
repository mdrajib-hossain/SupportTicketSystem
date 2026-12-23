using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketPriority : BaseEntity
    {
        public TicketPriority(Guid id) : base(id)
        {
        }

        public string Name { get; set; }
    }
}
