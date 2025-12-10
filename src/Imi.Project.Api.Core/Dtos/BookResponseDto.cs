using Imi.Project.Api.Core.Dtos.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Imi.Project.Api.Core.Dtos
{
    public class BookResponseDto : BaseDto
    {
        public string Titel { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int AmountPages { get; set; }

        public Guid AuthorId { get; set; }
        public Guid CategoryId { get; set; }
        public ICollection<UserResponseDto> Users { get; set; }
    }
}
