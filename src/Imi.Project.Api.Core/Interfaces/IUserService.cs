using Imi.Project.Api.Core.Dtos;
using Imi.Project.Api.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Imi.Project.Api.Core.Interfaces
{
    public interface IUserService
    {
        IEnumerable<UserResponseDto> ListAll();
        Task<UserResponseDto> GetByIdAsync(Guid id);

        Task<UserResponseDto> AddAsync(UserRequestDto userRequestDto);
        Task<UserResponseDto> UpdateAsync(UserRequestDto userRequestDto);
        Task DeleteAsync(User id);
    }
}
