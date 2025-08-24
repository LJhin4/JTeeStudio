using System;

namespace TeeStudioAPI.Database.DTOs
{
    public class UserDesignElementDto
    {
        public long? Id { get; set; }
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
    }
}