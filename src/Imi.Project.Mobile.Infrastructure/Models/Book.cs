using System;
using System.Collections.Generic;
using System.Text;

namespace Imi.Project.Mobile.Infrastructure.Models
{
    public class Book
    {
        public Guid Id { get; set; }
        public string Titel { get; set; }
        public int AmountPages { get; set; }
        public DateTime ReleaseDate { get; set; }
    }
}
