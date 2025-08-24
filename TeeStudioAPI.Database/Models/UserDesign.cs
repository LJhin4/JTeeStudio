using System;
using System.Collections.Generic;

namespace TeeStudioAPI.Database.Models;

public partial class UserDesign
{
    public long Id { get; set; }

    public int UserId { get; set; }

    public long ProductVarianId { get; set; }

    public string DesignName { get; set; } = null!;

    public string? DesignFrontUrl { get; set; }

    public string? DesignBackUrl { get; set; }

    public bool IsPublic { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public byte RecordStatus { get; set; }
}
