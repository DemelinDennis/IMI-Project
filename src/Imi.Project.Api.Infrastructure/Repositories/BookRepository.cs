using Imi.Project.Api.Core.Entities;
using Imi.Project.Api.Core.Interfaces;
using Imi.Project.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Imi.Project.Api.Infrastructure.Repositories
{
    public class BookRepository : BaseRepository<Book>, IBookRepository
    {
        public BookRepository(BookDbContext dbContext) : base(dbContext) { }

        public override IQueryable<Book> GetAll()
        {
            return _dbContext.Books.AsNoTracking()
                .Include(ub => ub.UserBooks)
                .ThenInclude(u => u.User).AsQueryable();
        }
    }
}
