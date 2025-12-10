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
    public class BooksController : ControllerBase
    {
        protected readonly IBookService _bookService;
        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var books = await _bookService.ListAllAsync();
            return Ok(books);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            { return NotFound($"No book with an id of{id}"); }
            return Ok(book);
        }
        [HttpPost]
        public async Task<IActionResult> AddAsync(BookRequestDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState.Values);
            }
            await _bookService.AddAsync(bookDto);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(BookRequestDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var bookResponseDto = await _bookService.UpdateAsync(bookDto);
            return Ok(bookResponseDto);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound($"Book with ID {id} does not exist");
            }
            await _bookService.DeleteAsync(id);
            return Ok();
        }
    }
}
