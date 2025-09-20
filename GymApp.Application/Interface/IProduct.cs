using GymApp.Core.DTO.ProductDTO;
using GymApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymApp.Application.Interface
{
    public interface IProduct
    {
        Task<List<ProductModel>> GetProducts();
        Task<ProductModel> GetProductById(int id);
        Task<ProductModel?> CreateNewProduct(ProductDto productdto);
        Task<ProductDto?> Update(int Id, ProductDto MdTO);
        Task<int> Delete(int Id);
    }
}
