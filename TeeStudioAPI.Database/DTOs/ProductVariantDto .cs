using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace TeeStudioAPI.Database.DTOs;


public class ProductVariantDto
{
    public long? Id { get; set; }
    public long ProductId { get; set; }
    public byte? ColorId { get; set; }
    public byte? SizeId { get; set; }
    public string? Sku { get; set; }
    public decimal Price { get; set; } = 0;
    public int StockQuantity { get; set; } = 0;
    public IFormFile? ImageFile { get; set; }
    public string? ImageUrl { get; set; }
    public IFormFile? ImageBackFile { get; set; }
    public string? ImageBackUrl { get; set; }
}