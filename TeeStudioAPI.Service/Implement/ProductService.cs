using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using TeeStudioAPI.Database.Context;
using TeeStudioAPI.Database.DTOs;
using TeeStudioAPI.Database.Models;
using TeeStudioAPI.Database.Object;
using TeeStudioAPI.Service.Interface;

namespace TeeStudioAPI.Service.Implement
{
    public class ProductService : IProductService
    {
        private readonly EComDbContext _db;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        private readonly ExtensionService _extensionService;

        public ProductService(EComDbContext db, IMapper mapper, IWebHostEnvironment env, IConfiguration config, ExtensionService extensionService)
        {
            _db = db;
            _mapper = mapper;
            _env = env;
            _config = config;
            _extensionService = extensionService;
        }

        #region Product CRUD
        public async Task<Result<Product?>> GetProductByIdAsync(long id)
        {
            var product = await _db.Products.FirstOrDefaultAsync(x => x.Id == id && x.RecordStatus != 99);
            if (product == null)
                return new Result<Product?> { Success = false, Message = "Product not found." };
            return new Result<Product?> { Success = true, Data = product };
        }

        public async Task<Result<List<Product>>> GetAllProductsAsync()
        {
            var products = await _db.Products.Where(x => x.RecordStatus != 99).ToListAsync();
            return new Result<List<Product>> { Success = true, Data = products };
        }
        public async Task<Result<Product>> SaveProductAsync(ProductDto productDto)
        {
            if (productDto.Id.HasValue && productDto.Id.Value > 0)
            {
                var productResult = await _db.Products.FirstOrDefaultAsync(x => x.Id == productDto.Id && x.RecordStatus != 99);
                if (productResult == null)
                {
                    return new Result<Product> { Success = false, Message = "Product not found." };
                }
                else
                {
                    var product = productResult;
                    product.ProductName = productDto.ProductName;
                    product.Description = productDto.Description;
                    product.BrandId = productDto.BrandId;
                    product.MaterialId = productDto.MaterialId;
                    product.IsCustomizable = productDto.IsCustomizable;
                    product.ModifiedOn = DateTime.Now;

                    _db.Products.Update(product);
                    await _db.SaveChangesAsync();
                    return new Result<Product> { Success = true, Data = product };
                }
            }
            else
            {
                var product = _mapper.Map<Product>(productDto);
                _db.Products.Add(product);
                await _db.SaveChangesAsync();
                return new Result<Product> { Success = true, Data = product };
            }
        }

        public async Task<Result<bool>> DeleteProductAsync(long id)
        {
            var product = await _db.Products.FirstOrDefaultAsync(x => x.Id == id && x.RecordStatus != 99);
            if (product == null)
                return new Result<bool> { Success = false, Message = "Product not found." };
            product.RecordStatus = 99;
            product.ModifiedOn = DateTime.Now;
            await _db.SaveChangesAsync();
            return new Result<bool> { Success = true, Data = true };
        }
        #endregion

        #region ProductVariant CRUD
        public async Task<Result<ProductVariant?>> GetProductVariantByIdAsync(long id)
        {
            var variant = await _db.ProductVariants.FirstOrDefaultAsync(x => x.Id == id && x.RecordStatus != 99);
            if (variant == null)
                return new Result<ProductVariant?> { Success = false, Message = "ProductVariant not found." };
            return new Result<ProductVariant?> { Success = true, Data = variant };
        }

        public async Task<Result<List<ProductVariant>>> GetVariantsByProductIdAsync(long productId)
        {
            var variants = await _db.ProductVariants
                .Where(x => x.ProductId == productId && x.RecordStatus != 99)
                .ToListAsync();
            return new Result<List<ProductVariant>> { Success = true, Data = variants };
        }
        public async Task<Result<ProductVariant>> SaveProductVariantAsync(ProductVariantDto variantDto, HttpRequest Request)
        {
            // Handle file upload (if any)
            var fileName = "";
            byte[] imageBytes = null;
            var fileBackName = "";
            byte[] imageBackBytes = null;
            var pathSave = _config["FolderSave:Upload"];

            if (variantDto.ImageFile != null && variantDto.ImageFile.Length > 0)
            {
                fileName = $"variant_{Guid.NewGuid()}_{variantDto.ImageFile.FileName}";

                using (var ms = new MemoryStream())
                {
                    await variantDto.ImageFile.CopyToAsync(ms);
                    imageBytes = ms.ToArray();
                }
            }
            if (variantDto.ImageBackFile != null && variantDto.ImageBackFile.Length > 0)
            {
                fileBackName = $"variantback_{Guid.NewGuid()}_{variantDto.ImageFile.FileName}";

                using (var ms = new MemoryStream())
                {
                    await variantDto.ImageBackFile.CopyToAsync(ms);
                    imageBackBytes = ms.ToArray();
                }

            }

            // Check existing variant
            if (variantDto.Id.HasValue && variantDto.Id.Value > 0)
            {
                var variantResult = await _db.ProductVariants.FirstOrDefaultAsync(x => x.Id == variantDto.Id && x.RecordStatus != 99);
                if (variantResult == null)
                {
                    return new Result<ProductVariant> { Success = false, Message = "Product not found." };
                }
                else
                {
                    var variant = variantResult;
                    variant.ColorId = variantDto.ColorId;
                    variant.SizeId = variantDto.SizeId;
                    variant.Sku = variantDto.Sku;
                    variant.Price = variantDto.Price;
                    variant.StockQuantity = variantDto.StockQuantity;
                    variant.ModifiedOn = DateTime.Now;
                    if(!string.IsNullOrEmpty(fileName) && imageBytes != null
                        && !string.IsNullOrEmpty(variant.ImageUrl)
                        && variant.ImageUrl.Split('/').Last().ToString() == variantDto.ImageFile.FileName)
                    {
                        var resultSave = await _extensionService.SaveFile(fileName, imageBytes, pathSave);
                        if (resultSave.Success)
                        {
                            variant.ImageUrl = $"{Request.Scheme}://{Request.Host}{resultSave.Data}";
                        }
                        else
                        {
                            return new Result<ProductVariant> { Success = false, Message = resultSave.Message ?? "Failed to update image for ProductVariant." };
                        }
                    }
                    if (!string.IsNullOrEmpty(fileBackName) && imageBackBytes != null
                        && !string.IsNullOrEmpty(variant.ImageBackUrl)
                        && variant.ImageBackUrl.Split('/').Last().ToString() == variantDto.ImageBackFile.FileName)
                    {
                        var resultSave = await _extensionService.SaveFile(fileBackName, imageBackBytes, pathSave);
                        if (resultSave.Success)
                        {
                            variant.ImageBackUrl = $"{Request.Scheme}://{Request.Host}{resultSave.Data}";
                        }
                        else
                        {
                            return new Result<ProductVariant> { Success = false, Message = resultSave.Message ?? "Failed to update image for ProductVariant." };
                        }
                    }

                    _db.ProductVariants.Update(variant);
                    await _db.SaveChangesAsync();
                    return new Result<ProductVariant> { Success = true, Data = variant };
                }
            }
            else
            {
                var variant = _mapper.Map<ProductVariant>(variantDto);
                if (imageBytes != null)
                {
                    var resultSave = await _extensionService.SaveFile(fileName, imageBytes, pathSave);
                    if (resultSave.Success)
                    {
                        variant.ImageUrl = $"{Request.Scheme}://{Request.Host}{resultSave.Data}";
                    }
                    else
                    {
                        return new Result<ProductVariant> { Success = false, Message = resultSave.Message ?? "Failed to save image for ProductVariant." };
                    }
                }
                if (imageBackBytes != null)
                {
                    var resultSaveBack = await _extensionService.SaveFile(fileBackName, imageBackBytes, pathSave);
                    if (resultSaveBack.Success)
                    {
                        variant.ImageBackUrl = $"{Request.Scheme}://{Request.Host}{resultSaveBack.Data}";
                    }
                    else
                    {
                         return new Result<ProductVariant> { Success = false, Message = resultSaveBack.Message ?? "Failed to save image for ProductVariant." };
                    }    
                }

                _db.ProductVariants.Add(variant);
                await _db.SaveChangesAsync();
                return new Result<ProductVariant> { Success = true, Data = variant };
            }
        }

        public async Task<Result<bool>> DeleteProductVariantAsync(long id)
        {
            var variant = await _db.ProductVariants.FirstOrDefaultAsync(x => x.Id == id && x.RecordStatus != 99);
            if (variant == null)
                return new Result<bool> { Success = false, Message = "ProductVariant not found." };
            variant.RecordStatus = 99;
            variant.ModifiedOn = DateTime.Now;
            await _db.SaveChangesAsync();
            return new Result<bool> { Success = true, Data = true };
        }
        #endregion
    }
}