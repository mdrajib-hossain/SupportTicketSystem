using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupportTicketSystem.Domain.Entities
{
    public class User : BaseEntity
    {
        public User(Guid id) : base(id)
        {
        }


        private string _firstName;
        private string _lastName;
        private string _email;
        private string? _phoneNumber;
        private string _passwordHash;

        public string Username { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; } = string.Empty;

        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string? PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }

        public string PasswordHash
        {
            get { return _passwordHash; }
            set { _passwordHash = value; }
        }



    }
}
