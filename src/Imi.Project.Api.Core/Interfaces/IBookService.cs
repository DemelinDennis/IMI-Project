using Imi.Project.Api.Core.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Imi.Project.Api.Core.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookResponseDto>> ListAllAsync();
        Task<BookResponseDto> GetByIdAsync(Guid id);

        Task<BookResponseDto> AddAsync(BookRequestDto bookRequestDto);
        Task<BookResponseDto> UpdateAsync(BookRequestDto bookRequestDto);
        Task DeleteAsync(Guid id);
    }
}
