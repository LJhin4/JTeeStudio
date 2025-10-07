using System;
using System.Collections.Generic;

namespace TeeStudioAPI.Database.Models;

public partial class Image
{
    public long Id { get; set; }

    public int UserId { get; set; }

    public string? Promt { get; set; }

    public string? StorageUrl { get; set; }

    public string? FileName { get; set; }

    public int? SourceType { get; set; }

    public bool IsUpload { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public string? CreatedName { get; set; }

    public DateTime ModifiedOn { get; set; }

    public int? ModifiedBy { get; set; }

    public string? ModifiedName { get; set; }

    public byte RecordStatus { get; set; }
}
