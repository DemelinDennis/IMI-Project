using Imi.Project.Mobile.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imi.Project.Mobile.Core.Services.Mocking
{
    public class MockBookService : IBookService
    {
        private static List<Book> books = new List<Book>
        {
            new Book{
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Titel = "Book 1",
                AmountPages= 200,
                ReleaseDate = DateTime.ParseExact("14-01-2010", "dd-MM-yyyy", null)
            }
        };
        public async Task<IEnumerable<Book>> GetAllBook()
        {
            return await Task.FromResult(books);
        }
        public async Task<Book> AddBook(Book book)
        {
            books.Add(book);
            return await Task.FromResult(book);
        }        
    }
}
