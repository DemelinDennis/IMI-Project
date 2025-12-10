using Imi.Project.Api.Core.Entities.Base;
using System;
using System.Collections.Generic;

namespace Imi.Project.Api.Core.Entities
{
    public class Book : EntityBase
    {
        public string Titel { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int AmountPages { get; set; }
        public Guid AuthorId { get; set; }
        public Author Author { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<UserBook> UserBooks { get; set; }
    }
}
