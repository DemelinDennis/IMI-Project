using Imi.Project.Blazor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Imi.Project.Blazor.Services
{
    public class UsersService : ICRUDService<UserListItem, UserItem>
    {
        static List<UserItem> users = new List<UserItem> {
            new UserItem() { Id = 1, Name = "Name 1", LoginName = "LoginName 1" },
            new UserItem() { Id = 2, Name = "Name 2", LoginName = "LoginName 2" },
            new UserItem() { Id = 3, Name = "Name 3", LoginName = "LoginName 3" }
        };
        public Task Create(UserItem item)
        {
            item.Id = users.Count() > 0 ? users.Max(x => x.Id) + 1 : 1;
            users.Add(item);
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var user = users.SingleOrDefault(x => x.Id == id);
            if (user == null) throw new ArgumentException("user not found!");
            users.Remove(user);
            return Task.CompletedTask;
        }

        public Task<UserItem> Get(int id)
        {
            var article = users.SingleOrDefault(x => x.Id == id);
            return Task.FromResult(article);
        }

        public Task<UserListItem[]> GetList()
        {
            return Task.FromResult(
                users.Select(x => new UserListItem()
                {
                    Id = x.Id,
                    Name = x.Name,
                    LoginName = x.LoginName
                }).ToArray()
            );
        }

        public Task<UserItem> GetNew()
        {
            return Task.FromResult(
                 new UserItem()
             );
        }

        public Task Update(UserItem item)
        {
            var user = users.SingleOrDefault(x => x.Id == item.Id);
            if (user == null) throw new ArgumentException("user not found!");
            user.Name = item.Name;
            user.LoginName = item.LoginName;
            return Task.CompletedTask;
        }
    }
}
