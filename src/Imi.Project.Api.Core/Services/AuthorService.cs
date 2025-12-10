using Imi.Project.Api.Core.Dtos;
using Imi.Project.Api.Core.Entities;
using Imi.Project.Api.Core.Helpers;
using Imi.Project.Api.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Imi.Project.Api.Core.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        public AuthorService(IAuthorRepository authorRepository) { _authorRepository = authorRepository; }
        public async Task<AuthorResponseDto> GetByIdAsync(Guid id)
        {
            var author = await _authorRepository.GetByIdAsync(id);

            var authorDtos = author.MapToDto();

            return authorDtos;
        }

        public async Task<IEnumerable<AuthorResponseDto>> ListAllAsync()
        {
            var author = await _authorRepository.ListAllAsync(); ;

            var authorDtos = author.MapToDto();

            return authorDtos;

        }
        public async Task DeleteAsync(Guid id)
        {
            await _authorRepository.DeleteAsync(id);
        }

        public async Task<AuthorResponseDto> AddAsync(AuthorRequestDto authorRequestDto)
        {
            var authorEntity = new Author { Id = authorRequestDto.Id, Name = authorRequestDto.Name, FirstName = authorRequestDto.FirstName, Nationality = authorRequestDto.Nationality, Sex = authorRequestDto.Sex };
            var author = await _authorRepository.AddAsync(authorEntity);
            var map = author.MapToDto();
            return map;
        }

        public async Task<AuthorResponseDto> UpdateAsync(AuthorRequestDto authorRequestDto)
        {
            var authorEntity = new Author { Id = authorRequestDto.Id, Name = authorRequestDto.Name, FirstName = authorRequestDto.FirstName, Nationality = authorRequestDto.Nationality, Sex = authorRequestDto.Sex };
            var author = await _authorRepository.UpdateAsync(authorEntity);
            var map = author.MapToDto();
            return map;
        }

    }
}
