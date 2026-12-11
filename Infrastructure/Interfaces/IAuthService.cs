using Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Interfaces
{
    public interface IAuthService
    {
        AuthResponseDto Register(RegisterDto registerDto);
        AuthResponseDto Login(LoginDto loginDto);
    }
}
