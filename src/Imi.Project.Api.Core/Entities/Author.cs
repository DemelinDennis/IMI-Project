using Imi.Project.Api.Core.Entities.Base;
using System.Collections.Generic;

namespace Imi.Project.Api.Core.Entities
{
    public class Author : EntityBase
    {
        public string Name { get; set; }

        public string FirstName { get; set; }

        public string Nationality { get; set; }

        public string Sex { get; set; }
        public ICollection<Book> Books { get; set; }
    }
}
