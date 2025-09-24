using GymApp.Core.DTO.ProductDTO;


namespace GymApp.Application
{
    public interface Irepository
    {
        Task<ProductDto> getallproductDB(ProductDto productDto);
    }
}
