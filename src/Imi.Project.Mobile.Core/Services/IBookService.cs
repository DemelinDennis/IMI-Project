using Imi.Project.Mobile.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Imi.Project.Mobile.Core.Services
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBook();
        Task<Book> AddBook(Book book);
    }
}
