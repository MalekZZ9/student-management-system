using Core.DTOs;
using Core.Models;
using DataAccess.Interfaces;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<UserAccount> _userRepository;
        private readonly IGenericRepository<Person> _personRepository;
        private readonly IConfiguration _configuration;

        public AuthService(
            IGenericRepository<UserAccount> userRepository,
            IGenericRepository<Person> personRepository,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _personRepository = personRepository;
            _configuration = configuration;
        }

        public AuthResponseDto Register(RegisterDto registerDto)
        {
            if (_personRepository.GetById(registerDto.PersonId) == null)
            {
                throw new ArgumentException("Person was not found.");
            }

            List<UserAccount> users = _userRepository.GetAll();

            if (users.Any(user => user.UserName.Equals(
                registerDto.UserName,
                StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Username is already in use.");
            }

            if (users.Any(user => user.PersonId == registerDto.PersonId))
            {
                throw new InvalidOperationException(
                    "This person already has an account.");
            }

            UserAccount account = new UserAccount
            {
                PersonId = registerDto.PersonId,
                UserName = registerDto.UserName,
                Password = registerDto.Password,
                Role = "Student"
            };

            _userRepository.Add(account);

            return CreateResponse(account);
        }

        public AuthResponseDto Login(LoginDto loginDto)
        {
            UserAccount? account = _userRepository.GetAll()
                .FirstOrDefault(user => user.UserName.Equals(
                    loginDto.UserName,
                    StringComparison.OrdinalIgnoreCase));

            if (account == null || account.Password != loginDto.Password)
            {
                throw new UnauthorizedAccessException(
                    "Username or password is incorrect.");
            }

            return CreateResponse(account);
        }

        private AuthResponseDto CreateResponse(UserAccount account)
        {
            string key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT key is missing.");
            string issuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException("JWT issuer is missing.");
            string audience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException("JWT audience is missing.");

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.UserAccountId.ToString()),
                new Claim(ClaimTypes.Name, account.UserName),
                new Claim(ClaimTypes.Role, account.Role)
            };

            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));
            SigningCredentials credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials);

            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                UserName = account.UserName,
                Role = account.Role
            };
        }
    }
}
