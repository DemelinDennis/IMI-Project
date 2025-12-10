using Imi.Project.Api.Core.Dtos;
using Imi.Project.Api.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Imi.Project.Api.Core.Helpers
{
    public static class DtoMapper
    {
        public static IEnumerable<CategoryResponseDto> MapToDto(this IEnumerable<Category> categoryEntities)
        {
            return categoryEntities.Select(ae => ae.MapToDto());
        }

        public static CategoryResponseDto MapToDto(this Category categoryEntity)
        {
            return new CategoryResponseDto
            {
                Id = categoryEntity.Id,
                CategoryName = categoryEntity.CategoryName
            };
        }
        
        public static IEnumerable<AuthorResponseDto> MapToDto(this IEnumerable<Author> authorEntities)
        {
            return authorEntities.Select(ae => ae.MapToDto());
        }

        public static AuthorResponseDto MapToDto(this Author authorEntity)
        {
            return new AuthorResponseDto
            {
                Id = authorEntity.Id,
                Name = authorEntity.Name,
                FirstName = authorEntity.FirstName,
                Nationality = authorEntity.Nationality,
                Sex = authorEntity.Sex
            };
        }
        public static IEnumerable<UserResponseDto> MapToDto(this IEnumerable<User> userEntities)
        {
            return userEntities.Select(ae => ae.MapToDto());
        }

        public static UserResponseDto MapToDto(this User userEntities)
        {
            return new UserResponseDto
            {
                Id = userEntities.Id,
                Name = userEntities.Name,
                FirstName = userEntities.FirstName,
                UserName = userEntities.UserName,
                UserType = userEntities.UserType
            };
        }

        public static IEnumerable<BookResponseDto> MapToDto(this IEnumerable<Book> bookEntities)
        {
            return bookEntities.Select(ae => ae.MapToDto());
        }
        public static BookResponseDto MapToDto(this Book bookEntitites)
        {
            return new BookResponseDto
            {
                Id = bookEntitites.Id,
                Titel = bookEntitites.Titel,
                AmountPages = bookEntitites.AmountPages,
                ReleaseDate = bookEntitites.ReleaseDate,
                AuthorId = bookEntitites.AuthorId,
                CategoryId = bookEntitites.CategoryId
                
            };
        }
        // MANY TO MANY TRY
        /*
        public static Book MapToDto(this BookRequestDto bookRequest)
        {
            List<UserBook> user = new List<UserBook>();
            bookRequest.Users.ToList().ForEach(u => user.Add(new UserBook { UserId = u.Id, BookId = bookRequest.Id }));

            return new Book
            {
                Id = bookRequest.Id,
                AmountPages = bookRequest.AmountPages,
                ReleaseDate = bookRequest.ReleaseDate,
                AuthorId = bookRequest.AuthorId,
                CategoryId = bookRequest.CategoryId
            };
        }
        */
    }
}
