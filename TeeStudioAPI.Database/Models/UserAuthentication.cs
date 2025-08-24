using System;
using System.Collections.Generic;

namespace TeeStudioAPI.Database.Models;

public partial class UserAuthentication
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? Provider { get; set; }

    public string? ProviderUserId { get; set; }

    public ClientTypeEnum? ClientType { get; set; } // 1: web, 2: mobile

    public DateTime CreatedOn { get; set; }

    public DateTime ModifiedOn { get; set; }

    public DateTime LastLoginOn { get; set; }

    public byte RecordStatus { get; set; }
}

public enum ClientTypeEnum : byte
{
    Web = 1,
    Mobile = 2
}
