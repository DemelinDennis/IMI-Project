using Imi.Project.Api.Core.Entities.Base;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace Imi.Project.Api.Core.Entities
{
    public class User : IdentityUser<Guid>
    {
        public string Name { get; set; }
        public string FirstName { get; set; }
        public string  UserType { get; set; }
        public ICollection<UserBook> UserBooks { get; set; }
    }
}
