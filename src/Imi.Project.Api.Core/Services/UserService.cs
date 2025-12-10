using Imi.Project.Api.Core.Dtos;
using Imi.Project.Api.Core.Entities;
using Imi.Project.Api.Core.Helpers;
using Imi.Project.Api.Core.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Imi.Project.Api.Core.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        public UserService(UserManager<User> userManager) { _userManager = userManager; }
        public async Task<UserResponseDto> AddAsync(UserRequestDto userRequestDto)
        {
            var userEntity = new User { Id = userRequestDto.Id, FirstName = userRequestDto.FirstName, Name = userRequestDto.Name, UserName = userRequestDto.UserName, UserType = userRequestDto.UserType };
            var result = await _userManager.CreateAsync(userEntity);
            if (result.Succeeded)
            {
                var user = await _userManager.FindByIdAsync(userRequestDto.Id.ToString());
                var map = user.MapToDto();
                return map;
            }
            return null;
        }

        public async Task DeleteAsync(User id)
        {
            await _userManager.DeleteAsync(id);
        }

        public async Task<UserResponseDto> GetByIdAsync(Guid id)
        {
            var users = await _userManager.FindByIdAsync(id.ToString());

            var userDtos = users.MapToDto();

            return userDtos;
        }

        public IEnumerable<UserResponseDto> ListAll()
        {
            var users = _userManager.Users;

            var userDtos = users.MapToDto();

            return userDtos;
        }

        public async Task<UserResponseDto> UpdateAsync(UserRequestDto userRequestDto)
        {
            var userEntity = new User { Id = userRequestDto.Id, FirstName = userRequestDto.FirstName, Name = userRequestDto.Name, UserName = userRequestDto.UserName, UserType = userRequestDto.UserType };
            var result = await _userManager.UpdateAsync(userEntity);
            if (result.Succeeded)
            {
                var user = await _userManager.FindByIdAsync(userRequestDto.Id.ToString());
                var map = user.MapToDto();
                return map;
            }
            return null;
        }
    }
}
