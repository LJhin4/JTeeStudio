using System;
using System.Collections.Generic;

namespace TeeStudioAPI.Database.Models;

public partial class UserDesignElement
{
    public long Id { get; set; }

    public long? UserDesignId { get; set; }

    public long? ImageId { get; set; }

    public int? ScaleX { get; set; }

    public int? ScaleY { get; set; }

    public string? Content { get; set; }

    public int? FontSize { get; set; }

    public string? Color { get; set; }

    public string? FontFamily { get; set; }

    public int? PositionX { get; set; }

    public int? PositionY { get; set; }

    public double? Rotation { get; set; }

    public bool IsText { get; set; }

    public bool IsBack { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public string? CreatedName { get; set; }

    public DateTime ModifiedOn { get; set; }

    public int? ModifiedBy { get; set; }

    public string? ModifiedName { get; set; }

    public byte RecordStatus { get; set; }
}
