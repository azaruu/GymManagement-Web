using GymApp.API.Responses;
using GymApp.Application.Interface;
using GymApp.Core.DTO.AuthDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GymApp.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationServices _authenticationServices;

        public AuthenticationController(IAuthenticationServices authenticationServices)
        {
            _authenticationServices = authenticationServices;
        }


        [HttpPost("Register")]
        public async Task<ActionResult> Registering(RegisterDto registerDto)
        {
            try
            {
                var Regitering = await _authenticationServices.regiseter(registerDto);
                var Response = new ApiResponse<object>
                {
                    IsSuccess = true,
                    StatusMessage = "Registered Successfull",
                    Data = Regitering,
                    StatusCode = 200,

                };

                return Ok(Response);
            }
            catch (Exception ex)
            {
                return BadRequest("Register :" + ex.Message);
            }

        }

        [HttpPost("Login")]
        public async Task<ActionResult> Login(LoginDto loginDto)
        {
            try
            {
                var token = await _authenticationServices.login(loginDto);

                Response.Cookies.Append("auth", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddHours(1)
                });

                return Ok(new ApiResponse<object>
                {
                    IsSuccess = true,
                    StatusMessage = "Login Successful",
                    Data = new { token }, // ✅ always return { token }
                    StatusCode = 200,
                });
            }
            catch (Exception ex)
            {
                return Unauthorized("Login :" + ex.Message);
            }
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("auth");
            return Ok(new { message = "Logged out successfully" });
        }

        [Authorize]
        [HttpGet("profile")]
        public IActionResult Profile()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            return Ok($"Welcome, {email}");
        }

        [HttpPut("BlockMember")]
        public async Task<IActionResult> BlockMember([FromBody] BlockMemberDto dto)
        {
            var result = await _authenticationServices.BlockMemberAsync(dto.MemberId, dto.Block);
            if (!result) return NotFound("Member not found");

            string status = dto.Block ? "blocked" : "unblocked";
            return Ok($"Member {dto.MemberId} has been {status} successfully.");
        }
    }
}
