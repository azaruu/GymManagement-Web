using GymApp.Core.DTO.CartDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymApp.Application.Interface
{
    public interface ICartService
    {
        Task AddToCart(int userId, int productId, int quantity);
        Task<List<CartResponseDto>> GetCartItems(int userId);
        Task RemoveFromCart(int userId, int productId);
        Task ClearCart(int userId);
    }
}
