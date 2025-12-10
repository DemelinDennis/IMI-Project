using Imi.Project.Blazor.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Imi.Project.Blazor.Services
{
    public class AuthorsService : ICRUDService<AuthorListItem, AuthorItem>
    {
        static List<AuthorItem> authors = new List<AuthorItem>{
            new AuthorItem() { Id = 1, Name = "Name 1", FirstName = "Firstname 1", Nationality = "BE", Sex = "Male" },
            new AuthorItem() { Id = 2, Name = "Name 2", FirstName = "Firstname 2", Nationality = "BE", Sex = "Female" },
            new AuthorItem() { Id = 3, Name = "Name 3", FirstName = "Firstname 3", Nationality = "BE", Sex = "Male" },
        };

        public Task Create(AuthorItem item)
        {
            item.Id = authors.Count() > 0 ? authors.Max(x => x.Id) + 1 : 1;
            authors.Add(item);
            return Task.CompletedTask;
        }

        public Task Delete(int id)
        {
            var author = authors.SingleOrDefault(x => x.Id == id);
            if (author == null) throw new ArgumentException("author not found!");
            authors.Remove(author);
            return Task.CompletedTask;
        }

        public Task<AuthorItem> Get(int id)
        {
            return Task.FromResult(
               authors.SingleOrDefault(x => x.Id == id)
           );
        }

        public Task<AuthorListItem[]> GetList()
        {
            return Task.FromResult(
                authors.Select(x => new AuthorListItem()
                {
                    Id = x.Id,
                    Name = x.Name,
                    FirstName = x.FirstName,
                    Nationality = x.Nationality,
                    Sex = x.Sex
                }).ToArray()
            );
        }

        public Task<AuthorItem> GetNew()
        {
            return Task.FromResult(
                new AuthorItem()
            );
        }

        public Task Update(AuthorItem item)
        {
            var author = authors.SingleOrDefault(x => x.Id == item.Id);
            if (author == null) throw new ArgumentException("author not found!");
            author.Name = item.Name;
            author.FirstName = item.FirstName;
            author.Nationality = item.Nationality;
            author.Sex = item.Sex;
            return Task.CompletedTask;
        }
    }
}
