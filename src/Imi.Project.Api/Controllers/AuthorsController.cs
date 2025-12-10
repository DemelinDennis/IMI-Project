using Imi.Project.Api.Core.Dtos;
using Imi.Project.Api.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Imi.Project.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        protected readonly IAuthorService _authorService;
        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var authors = await _authorService.ListAllAsync();
            return Ok(authors);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var author = await _authorService.GetByIdAsync(id);
            if (author == null)
            { return NotFound($"No author with an id of{id}"); }
            return Ok(author);
        }
        [HttpPost]
        public async Task<IActionResult> AddAsync(AuthorRequestDto authorDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState.Values);
            }
            await _authorService.AddAsync(authorDto);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(AuthorRequestDto authorDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var authorResponseDto = await _authorService.UpdateAsync(authorDto);
            return Ok(authorResponseDto);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var artist = await _authorService.GetByIdAsync(id);
            if (artist == null)
            {
                return NotFound($"Author with ID {id} does not exist");
            }
            await _authorService.DeleteAsync(id);
            return Ok();
        }
    }
}
