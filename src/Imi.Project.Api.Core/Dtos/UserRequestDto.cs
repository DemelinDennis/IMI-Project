using Imi.Project.Api.Core.Dtos.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Imi.Project.Api.Core.Dtos
{
    public class UserRequestDto : BaseDto
    {        
        public string Name { get; set; }
        public string FirstName { get; set; }
        [Required]
        public string UserName { get; set; }
        public string UserType { get; set; }
    }
}
