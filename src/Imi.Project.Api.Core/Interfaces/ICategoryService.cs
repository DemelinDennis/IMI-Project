using Imi.Project.Api.Core.Dtos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Imi.Project.Api.Core.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDto>> ListAllAsync();
        Task<CategoryResponseDto> GetByIdAsync(Guid id);

        Task<CategoryResponseDto> AddAsync(CategoryRequestDto categoryRequestDto);
        Task<CategoryResponseDto> UpdateAsync(CategoryRequestDto categoryRequestDto);
        Task DeleteAsync(Guid id);
    }
}
