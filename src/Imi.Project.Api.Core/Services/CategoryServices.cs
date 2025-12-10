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
    public class CategoryServices : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryServices(ICategoryRepository categoryRepository) { _categoryRepository = categoryRepository; }
        public async Task<CategoryResponseDto> GetByIdAsync(Guid id)
        {
            var categories = await _categoryRepository.GetByIdAsync(id);

            var categoriesDtos = categories.MapToDto();

            return categoriesDtos;
        }

        public async Task<IEnumerable<CategoryResponseDto>> ListAllAsync()
        {
            var categories = await _categoryRepository.ListAllAsync(); ;

            var categoriesDtos = categories.MapToDto();

            return categoriesDtos;

        }
        public async Task DeleteAsync(Guid id)
        {
            await _categoryRepository.DeleteAsync(id);
        }

        public async Task<CategoryResponseDto> AddAsync(CategoryRequestDto categoryRequestDto)
        {
            var categoryEntity = new Category { Id = categoryRequestDto.Id, CategoryName = categoryRequestDto.CategoryName };
            var categories = await _categoryRepository.AddAsync(categoryEntity);
            var map = categories.MapToDto();
            return map;
        }

        public async Task<CategoryResponseDto> UpdateAsync(CategoryRequestDto categoryRequestDto)
        {
            var categoryEntity = new Category { Id = categoryRequestDto.Id ,CategoryName = categoryRequestDto.CategoryName };
            var categories = await _categoryRepository.UpdateAsync(categoryEntity);
            var map = categories.MapToDto();
            return map;
        }
    }
}
