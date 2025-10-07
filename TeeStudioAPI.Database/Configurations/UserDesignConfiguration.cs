using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeeStudioAPI.Database.Models;

namespace TeeStudioAPI.Database.Configurations
{
    public class UserDesignConfiguration : IEntityTypeConfiguration<UserDesign>
    {
        public void Configure(EntityTypeBuilder<UserDesign> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__UserDesi__3214EC07B3F2159B");

            entity.Property(e => e.CreatedName).HasMaxLength(100);
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DesignBackUrl).HasColumnType("text");
            entity.Property(e => e.DesignFrontUrl).HasColumnType("text");
            entity.Property(e => e.DesignName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedName).HasMaxLength(100);
            entity.Property(e => e.ModifiedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RecordStatus).HasDefaultValue((byte)1);
            entity.Property(e => e.Status).HasDefaultValue((byte)1);
        }
    }
}
