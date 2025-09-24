using GymApp.Application.Interface;
using GymApp.Core.DTO.CartDTO;
using GymApp.Core.Entities;
using GymApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymApp.Application.Services
{
    public class CartService : ICartService
    {
        private readonly AppDbContext _context;

        public CartService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddToCart(int userId, int productId, int quantity)
        {
            var cartItem = await _context.carts
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                cartItem = new Cart
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = quantity
                };
                _context.carts.Add(cartItem);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<List<CartResponseDto>> GetCartItems(int userId)
        {
            return await _context.carts
                .Where(c => c.UserId == userId)
                .Include(c => c.Product) // include product info
                .Select(c => new CartResponseDto
                {
                    CartId = c.CartId,
                    ProductId = c.ProductId,
                    ProductName = c.Product != null ? c.Product.ProductName : "Unknown Product",
                    Quantity = c.Quantity,
                    ProductPrice = c.Product != null ? c.Product.ProductPrice : 0
                })
                .ToListAsync();
        }

        public async Task RemoveFromCart(int userId, int productId)
        {
            var cartItem = await _context.carts
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

            if (cartItem != null)
            {
                _context.carts.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ClearCart(int userId)
        {
            var cartItems = await _context.carts.Where(c => c.UserId == userId).ToListAsync();
            _context.carts.RemoveRange(cartItems);
            await _context.SaveChangesAsync();
        }
    }
}
