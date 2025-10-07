using System;
using System.Collections.Generic;

namespace TeeStudioAPI.Database.Models;

public partial class Product
{
    public long Id { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Description { get; set; }

    public byte? BrandId { get; set; }

    public byte? MaterialId { get; set; }

    public bool IsCustomizable { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public string? CreatedName { get; set; }

    public DateTime ModifiedOn { get; set; }

    public int? ModifiedBy { get; set; }

    public string? ModifiedName { get; set; }

    public byte RecordStatus { get; set; }
}
