using GymApp.Application.Interface;
using GymApp.Core.Entities;
using GymApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace GymApp.Application.Services
{
    public class ProductService : IProduct
    {
        private readonly AppDbContext _appDbContext;

        public ProductService(AppDbContext DbContext)
        {
            _appDbContext = DbContext;
        }

        public async Task<List<ProductModel>> GetProducts()
        {
            return await _appDbContext.products.ToListAsync();
        }

        public async Task<ProductModel?> GetProductById(int id)
        {
            return await _appDbContext.products.FirstOrDefaultAsync(p => p.ProductID == id);
        }

        public async Task<ProductModel?> CreateNewProduct(ProductModel product)
        {
            await _appDbContext.products.AddAsync(product);
            await _appDbContext.SaveChangesAsync();
            return product;
        }

        public async Task<ProductModel?> Update(int id, ProductModel product)
        {
            var existing = await _appDbContext.products.FirstOrDefaultAsync(p => p.ProductID == id);
            if (existing == null) return null;

            existing.ProductName = product.ProductName;
            existing.ProductPrice = product.ProductPrice;
            existing.Brand = product.Brand;

            if (!string.IsNullOrEmpty(product.ImageFile))
                existing.ImageFile = product.ImageFile;

            await _appDbContext.SaveChangesAsync();
            return existing;
        }

        public async Task<string> Delete(int id)
        {
            var product = await _appDbContext.products.FirstOrDefaultAsync(p => p.ProductID == id);
            if (product == null) return "not found";

            _appDbContext.products.Remove(product);
            await _appDbContext.SaveChangesAsync();
            return "removed";
        }
    }
}
