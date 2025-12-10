using Imi.Project.Api.Core.Dtos.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Imi.Project.Api.Core.Dtos
{
    public class AuthorRequestDto : BaseDto
    {
       [Required]
        public string Name { get; set; }

        public string FirstName { get; set; }

        public string Nationality { get; set; }

        public string Sex { get; set; }
    }
}
