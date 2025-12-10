using Imi.Project.Api.Core.Dtos;
using Imi.Project.Api.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Imi.Project.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        protected readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var categories = await _categoryService.ListAllAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id) 
        { 
            var category = await _categoryService.GetByIdAsync(id); 
            if (category == null) 
                { return NotFound($"No category with an id of{id}"); }
            return Ok(category); 
        }
        [HttpPost]
        public async Task<IActionResult> AddAsync(CategoryRequestDto categoryDto) 
        { 
            if (!ModelState.IsValid) 
            { 
                return BadRequest(ModelState.Values); 
            } 
            await _categoryService.AddAsync(categoryDto); 
            return Ok(); 
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(CategoryRequestDto categoryDto) 
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var catResponseDto = await _categoryService.UpdateAsync(categoryDto);
            return Ok(catResponseDto);
        }
        [HttpDelete("{id}")] 
        public async Task<IActionResult> DeleteAsync(Guid id) 
        {
            var artist = await _categoryService.GetByIdAsync(id);
            if (artist == null)
            {
                return NotFound($"Category with ID {id} does not exist");
            }
            await _categoryService.DeleteAsync(id);
            return Ok();
        }
    }
}
