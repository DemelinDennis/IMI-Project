using Imi.Project.Api.Core.Entities;
using Imi.Project.Api.Core.Interfaces;
using Imi.Project.Api.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Imi.Project.Api.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly BookDbContext _dbContext;
        public UserRepository(BookDbContext dbContext) {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<User>> ListAllAsync()
        {
            return await _dbContext.Users.ToListAsync();
        }
    }
}
