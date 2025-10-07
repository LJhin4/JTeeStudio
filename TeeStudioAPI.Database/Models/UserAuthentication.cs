using System;
using System.Collections.Generic;
using TeeStudioAPI.Database.Object;

namespace TeeStudioAPI.Database.Models;

public partial class UserAuthentication
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? Provider { get; set; }

    public string? ProviderUserId { get; set; }

    public ClientTypeEnum? ClientType { get; set; }

    public DateTime CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public string? CreatedName { get; set; }

    public DateTime ModifiedOn { get; set; }

    public int? ModifiedBy { get; set; }

    public string? ModifiedName { get; set; }

    public DateTime LastLoginOn { get; set; }

    public byte RecordStatus { get; set; }
}
