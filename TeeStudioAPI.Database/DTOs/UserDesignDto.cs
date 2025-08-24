using Microsoft.AspNetCore.Http;
using System;

namespace TeeStudioAPI.Database.DTOs
{
    public class UserDesignDto
    {
        public long? Id { get; set; }
        public int? UserId { get; set; }
        public long ProductVarianId { get; set; }
        public string DesignName { get; set; } = null!;
        public IFormFile? DesignFrontFile { get; set; }
        public string? DesignFrontUrl { get; set; }
        public IFormFile? DesignBackFile { get; set; }
        public string? DesignBackUrl { get; set; }
        public bool IsPublic { get; set; }
    }
}