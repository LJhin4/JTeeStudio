using System;
using System.Collections.Generic;

namespace TeeStudioAPI.Database.DTOs;

public class ProductDto
{
    public long? Id { get; set; }
    public string ProductName { get; set; } = null!;
    public string? Description { get; set; }
    public byte? BrandId { get; set; }
    public byte? MaterialId { get; set; }
    public bool IsCustomizable { get; set; } = true;
}