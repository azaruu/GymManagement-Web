using GymApp.API.Responses;
using GymApp.Application.Interface;
using GymApp.Core.DTO.CartDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GymApp.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Require JWT for all actions
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private int GetUserId()
        {
            var userIdClaim = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("User ID not found in JWT.");

            return int.Parse(userIdClaim);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddToCart(CartItemDto dto)
        {
            try
            {
                int userId = GetUserId();
                await _cartService.AddToCart(userId, dto.ProductId, dto.Quantity);

                return Ok(new ApiResponse<object>
                {
                    IsSuccess = true,
                    StatusMessage = "Added to cart successfully",
                    Data = dto,
                    StatusCode = 200
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = ex.Message,
                    Data = null,
                    StatusCode = 401
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = "Add to cart failed: " + ex.Message,
                    Data = null,
                    StatusCode = 400
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            try
            {
                int userId = GetUserId();
                var items = await _cartService.GetCartItems(userId);

                return Ok(new ApiResponse<object>
                {
                    IsSuccess = true,
                    StatusMessage = "Cart retrieved successfully",
                    Data = items,
                    StatusCode = 200
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = ex.Message,
                    Data = null,
                    StatusCode = 401
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = "Error retrieving cart: " + ex.Message,
                    Data = null,
                    StatusCode = 500
                });
            }
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            try
            {
                int userId = GetUserId();
                await _cartService.RemoveFromCart(userId, productId);

                return Ok(new ApiResponse<object>
                {
                    IsSuccess = true,
                    StatusMessage = "Removed from cart successfully",
                    Data = productId,
                    StatusCode = 200
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = ex.Message,
                    Data = null,
                    StatusCode = 401
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = "Failed to remove item: " + ex.Message,
                    Data = null,
                    StatusCode = 500
                });
            }
        }

        [HttpDelete("Clear")]
        public async Task<IActionResult> ClearCart()
        {
            try
            {
                int userId = GetUserId();
                await _cartService.ClearCart(userId);

                return Ok(new ApiResponse<object>
                {
                    IsSuccess = true,
                    StatusMessage = "Cart cleared successfully",
                    Data = null,
                    StatusCode = 200
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = ex.Message,
                    Data = null,
                    StatusCode = 401
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = "Failed to clear cart: " + ex.Message,
                    Data = null,
                    StatusCode = 500
                });
            }
        }
    }
}
