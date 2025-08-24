using System;
using System.Collections.Generic;

namespace TeeStudioAPI.Database.Models;

public partial class OptionValue
{
    public int Id { get; set; }

    public byte OptionId { get; set; }

    public string OptionType { get; set; } = null!;

    public string OptionValue1 { get; set; } = null!;

    public string? HexCode { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public byte RecordStatus { get; set; }
}
