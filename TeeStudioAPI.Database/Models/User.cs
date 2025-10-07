using System;
using System.Collections.Generic;

namespace TeeStudioAPI.Database.Models;

public partial class User
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public bool EmailVerified { get; set; }

    public string? FullName { get; set; }

    public string? ProfileAvatarUrl { get; set; }

    public string? Phone { get; set; }

    public byte? UserStatus { get; set; }

    public DateTime? LastLoginOn { get; set; }

    public DateTime CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public string? CreatedName { get; set; }

    public DateTime ModifiedOn { get; set; }

    public int? ModifiedBy { get; set; }

    public string? ModifiedName { get; set; }

    public byte RecordStatus { get; set; }
}
