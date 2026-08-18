using IdentityService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace IdentityService.Application.Interfaces
{
    public interface IAuthService
    {
        public Task<ResponseDto> RegisterAsync(RegisterUserDto registerDto);
        public Task<ResponseDto> LoginAsync(LoginDto loginDto);
    }
}
