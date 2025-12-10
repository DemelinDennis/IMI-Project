using Imi.Project.Api.Core.Dtos.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Imi.Project.Api.Core.Dtos
{
    public class CategoryRequestDto : BaseDto
    {
        [Required(ErrorMessage = "{0}isrequired")]
        public string CategoryName { get; set;}
    }
}
