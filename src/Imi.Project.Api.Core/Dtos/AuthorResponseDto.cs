using Imi.Project.Api.Core.Dtos.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imi.Project.Api.Core.Dtos
{
    public class AuthorResponseDto : BaseDto
    {
        public string Name { get; set; }

        public string FirstName { get; set; }

        public string Nationality { get; set; }

        public string Sex { get; set; }
    }
}
