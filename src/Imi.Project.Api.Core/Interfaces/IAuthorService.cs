using Imi.Project.Api.Core.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Imi.Project.Api.Core.Interfaces
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorResponseDto>> ListAllAsync();
        Task<AuthorResponseDto> GetByIdAsync(Guid id);

        Task<AuthorResponseDto> AddAsync(AuthorRequestDto authorRequestDto);
        Task<AuthorResponseDto> UpdateAsync(AuthorRequestDto authorRequestDto);
        Task DeleteAsync(Guid id);
    }
}
