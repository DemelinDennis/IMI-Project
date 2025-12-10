using Imi.Project.Api.Core.Dtos;
using Imi.Project.Api.Core.Entities;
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
    public class UsersController : ControllerBase
    {
        protected readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _userService.ListAll();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            { return NotFound($"No user with an id of{id}"); }
            return Ok(user);
        }
        [HttpPost]
        public async Task<IActionResult> AddAsync(UserRequestDto userDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState.Values);
            }
            await _userService.AddAsync(userDto);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(UserRequestDto userDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var userResponseDto = await _userService.UpdateAsync(userDto);
            return Ok(userResponseDto);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(User id)
        {
            var artist = await _userService.GetByIdAsync(id.Id);
            if (artist == null)
            {
                return NotFound($"User with ID {id} does not exist");
            }
            await _userService.DeleteAsync(id);
            return Ok();
        }
    }
}
