using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Imi.Project.Blazor.Models
{
    public class UserItem
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public string LoginName { get; set; }
    }
}
