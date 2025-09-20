using GymApp.Core.DTO.AuthDTO;
using GymApp.Core.Entities;
using GymApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using GymApp.Application.Interface;

namespace GymApp.Application.Services
{
    public class AuthService : IAuthenticationServices
    {
        private readonly AppDbContext _appDbContext;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<RegisterModel> _passwordHasher = new();

        public AuthService(AppDbContext appDbContext, IConfiguration configuration)
        {
            _appDbContext = appDbContext;
            _configuration = configuration;
        }

        private string GenerateJwtToken(RegisterModel user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<RegisterModel> regiseter(RegisterDto registerDto)
        {
            var existing = await _appDbContext.regiseters
                .FirstOrDefaultAsync(U => U.Email == registerDto.Email);

            if (existing != null)
            {
                throw new Exception("This Email already exists, please try another one");
            }

            var isMember = await _appDbContext.Members.AnyAsync(M => M.Email == registerDto.Email);

            string role = registerDto.Email?.ToLower() switch
            {
                "admin@gym" => "admin",
                "trainer@gym" => "trainer",
                _ when isMember => "member",
                _ => "user"
            };

            var registered = new RegisterModel
            {
                FullName = registerDto.FullName,
                Email = registerDto.Email,
                Number = registerDto.Number,
                Role = role
            };

            registered.Password = _passwordHasher.HashPassword(registered, registerDto.Password);

            await _appDbContext.regiseters.AddAsync(registered);
            await _appDbContext.SaveChangesAsync();

            return registered; // ✅ return full user (without password ideally)
        }

        public async Task<string> login(LoginDto loginDto)
        {
            var existing = await _appDbContext.regiseters.FirstOrDefaultAsync(L => L.Email == loginDto.Email);

            if (existing == null)
            {
                throw new Exception("Invalid Email or Password");
            }

            // ✅ check password
            var result = _passwordHasher.VerifyHashedPassword(existing, existing.Password, loginDto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                throw new Exception("Invalid Email or Passwordhash");
            }

            // ✅ return JWT
            return GenerateJwtToken(existing);
        }

        public async Task<bool> BlockMemberAsync(int memberId, bool blockStatus)
        {
            var member = await _appDbContext.Members.FindAsync(memberId);
            if (member == null) return false;

            member.IsBlocked = blockStatus;
            await _appDbContext.SaveChangesAsync();

            return true;
        }
    }
}
