using GymApp.API.Responses;
using GymApp.Application.Interface;
using GymApp.Core.DTO.ProductDTO;
using GymApp.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GymApp.API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProduct _product;
        private readonly IWebHostEnvironment _env;

        public ProductController(IProduct product, IWebHostEnvironment env)
        {
            _product = product;
            _env = env;
        }

        [HttpGet]
        public async Task<ActionResult> GetAllProduct()
        {
            try
            {
                var products = await _product.GetProducts();
                return Ok(new ApiResponse<object>
                {
                    IsSuccess = true,
                    StatusMessage = "success",
                    Data = products,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = "Get Products Error: " + ex.Message,
                    Data = null,
                    StatusCode = 400
                });
            }
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult> ProductGetById(int Id)
        {
            var product = await _product.GetProductById(Id);
            if (product == null) return NotFound(new ApiResponse<object>
            {
                IsSuccess = false,
                StatusMessage = "Product Not Found",
                Data = null,
                StatusCode = 404
            });

            return Ok(new ApiResponse<object>
            {
                IsSuccess = true,
                StatusMessage = "success",
                Data = product,
                StatusCode = 200
            });
        }

        [HttpPost]
        public async Task<ActionResult> CreateProduct([FromForm] ProductDto dto)
        {
            try
            {
                string? filePath = null;

                if (dto.ImageFile != null)
                {
                    var uploads = Path.Combine(_env.WebRootPath, "images");
                    if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                    var fileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
                    filePath = "/images/" + fileName;

                    var fullPath = Path.Combine(uploads, fileName);
                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await dto.ImageFile.CopyToAsync(stream);
                }

                var product = new ProductModel
                {
                    ProductName = dto.ProductName,
                    ProductPrice = dto.ProductPrice,
                    Brand = dto.Brand,
                    ImageFile = filePath
                };

                await _product.CreateNewProduct(product);

                return Ok(new ApiResponse<object>
                {
                    StatusMessage = "Product created successfully",
                    Data = product,
                    IsSuccess = true,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = "Post Product Error: " + ex.Message,
                    Data = null,
                    StatusCode = 400
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProduct(int id, [FromForm] ProductDto dto)
        {
            try
            {
                var existingProduct = await _product.GetProductById(id);
                if (existingProduct == null)
                    return NotFound(new ApiResponse<object>
                    {
                        IsSuccess = false,
                        StatusMessage = "Product Not Found",
                        Data = null,
                        StatusCode = 404
                    });

                // Handle image file
                if (dto.ImageFile != null)
                {
                    var uploads = Path.Combine(_env.WebRootPath, "images");
                    if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                    var fileName = Guid.NewGuid() + Path.GetExtension(dto.ImageFile.FileName);
                    var filePath = "/images/" + fileName;

                    var fullPath = Path.Combine(uploads, fileName);
                    using var stream = new FileStream(fullPath, FileMode.Create);
                    await dto.ImageFile.CopyToAsync(stream);

                    existingProduct.ImageFile = filePath;
                }

                // Update other fields
                existingProduct.ProductName = dto.ProductName;
                existingProduct.ProductPrice = dto.ProductPrice;
                existingProduct.Brand = dto.Brand;

                var updated = await _product.Update(id, existingProduct);

                return Ok(new ApiResponse<object>
                {
                    StatusMessage = "Product updated successfully",
                    Data = updated,
                    IsSuccess = true,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = "Put Product Error: " + ex.Message,
                    Data = null,
                    StatusCode = 400
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            try
            {
                var result = await _product.Delete(id);
                if (result == "not found")
                    return NotFound(new ApiResponse<object>
                    {
                        IsSuccess = false,
                        StatusMessage = "Product Not Found",
                        Data = null,
                        StatusCode = 404
                    });

                return Ok(new ApiResponse<object>
                {
                    StatusMessage = "Product deleted successfully",
                    Data = id,
                    IsSuccess = true,
                    StatusCode = 200
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    IsSuccess = false,
                    StatusMessage = "Delete Product Error: " + ex.Message,
                    Data = null,
                    StatusCode = 400
                });
            }
        }
    }
}
