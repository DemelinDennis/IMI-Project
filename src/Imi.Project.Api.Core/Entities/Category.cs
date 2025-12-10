using Imi.Project.Api.Core.Entities.Base;
using System.Collections.Generic;

namespace Imi.Project.Api.Core.Entities
{
    public class Category : EntityBase
    {
        public string CategoryName { get; set; }
        public ICollection<Book> Books { get; set; }
    }
}
