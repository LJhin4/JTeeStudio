using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeeStudioAPI.Database.Models;

namespace TeeStudioAPI.Database.Configurations
{
    public class UserDesignElementConfiguration : IEntityTypeConfiguration<UserDesignElement>
    {
        public void Configure(EntityTypeBuilder<UserDesignElement> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__UserDesi__3214EC07ED8D762B");

            entity.Property(e => e.Color)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CreatedName).HasMaxLength(100);
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FontFamily)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedName).HasMaxLength(100);
            entity.Property(e => e.ModifiedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PositionX).HasColumnName("Position_x");
            entity.Property(e => e.PositionY).HasColumnName("Position_y");
            entity.Property(e => e.RecordStatus).HasDefaultValue((byte)1);
            entity.Property(e => e.ScaleX).HasColumnName("Scale_x");
            entity.Property(e => e.ScaleY).HasColumnName("Scale_y");
            entity.Property(e => e.Status).HasDefaultValue((byte)1);
        }
    }
}
