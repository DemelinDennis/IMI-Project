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
    public class BookService : IBookService
    {

        private readonly IBookRepository _bookRepository;
        public BookService(IBookRepository bookRepository) { _bookRepository = bookRepository; }
        public async Task<BookResponseDto> AddAsync(BookRequestDto bookRequestDto)
        {
            var bookEntity = new Book { Id = bookRequestDto.Id, AmountPages = bookRequestDto.AmountPages, ReleaseDate = bookRequestDto.ReleaseDate, Titel = bookRequestDto.Titel, AuthorId = bookRequestDto.AuthorId, CategoryId = bookRequestDto.CategoryId };
            var book = await _bookRepository.AddAsync(bookEntity);
            var map = book.MapToDto();
            return map;
        }

        public async Task DeleteAsync(Guid id)
        {
            await _bookRepository.DeleteAsync(id);
        }

        public async Task<BookResponseDto> GetByIdAsync(Guid id)
        {
            var author = await _bookRepository.GetByIdAsync(id);

            var authorDtos = author.MapToDto();

            return authorDtos;
        }

        public async Task<IEnumerable<BookResponseDto>> ListAllAsync()
        {
            var author = await _bookRepository.ListAllAsync(); ;

            var authorDtos = author.MapToDto();

            return authorDtos;
        }

        public async Task<BookResponseDto> UpdateAsync(BookRequestDto bookRequestDto)
        {
            var bookEntity = new Book { Id = bookRequestDto.Id, AmountPages = bookRequestDto.AmountPages, ReleaseDate = bookRequestDto.ReleaseDate, Titel = bookRequestDto.Titel, AuthorId = bookRequestDto.AuthorId, CategoryId = bookRequestDto.CategoryId};
            var book = await _bookRepository.UpdateAsync(bookEntity);
            var map = book.MapToDto();
            return map;
        }
    }
}
