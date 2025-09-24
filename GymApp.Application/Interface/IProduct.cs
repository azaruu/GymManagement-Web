using GymApp.Core.DTO.ProductDTO;
using GymApp.Core.Entities;

namespace GymApp.Application.Interface
{
    public interface IProduct
    {
        Task<List<ProductModel>> GetProducts();
        Task<ProductModel?> GetProductById(int id);
        Task<ProductModel?> CreateNewProduct(ProductModel product);
        Task<ProductModel?> Update(int id, ProductModel product);
        Task<string> Delete(int id);
    }
}
