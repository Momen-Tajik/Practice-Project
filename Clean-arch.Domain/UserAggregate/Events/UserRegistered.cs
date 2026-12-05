using Clean_arch.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Domain.UserAggregate.Events
{
    public class UserRegistered: BaseDomainEvent
    {
        public UserRegistered(Guid userId, string email)
        {
            UserId = userId;
            Email = email;
        }

        public Guid UserId { get; private set; }
        public string Email { get; private set; }
    }
}
