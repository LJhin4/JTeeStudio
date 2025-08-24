using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;

namespace TeeStudioAPI.Service.Interface
{
    public interface IProductService
    {
        // Product CRUD
        Task<Result<Product>> SaveProductAsync(ProductDto product);
        Task<Result<Product?>> GetProductByIdAsync(long id);
        Task<Result<List<Product>>> GetAllProductsAsync();
        Task<Result<bool>> DeleteProductAsync(long id);

        // ProductVariant CRUD
        Task<Result<ProductVariant>> SaveProductVariantAsync(ProductVariantDto variant, HttpRequest Request);
        Task<Result<ProductVariant?>> GetProductVariantByIdAsync(long id);
        Task<Result<List<ProductVariant>>> GetVariantsByProductIdAsync(long productId);
        Task<Result<bool>> DeleteProductVariantAsync(long id);
    }
}