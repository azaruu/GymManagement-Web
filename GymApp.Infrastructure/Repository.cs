using GymApp.Application;
using GymApp.Core.DTO.ProductDTO;
using GymApp.Infrastructure.Data;


namespace GymApp.Infrastructure
{

    public class Repository : Irepository
    {
        private readonly AppDbContext _dbContext;
        public Repository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ProductDto> getallproductDB(ProductDto productDto)
        {

            var prod = await _dbContext.AddAsync(productDto);
            await _dbContext.SaveChangesAsync();
            return productDto;
        }
    }
}
