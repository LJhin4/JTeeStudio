using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TeeStudioAPI.Database.Models;

namespace TeeStudioAPI.Database.Configurations
{
    public class OptionValueConfiguration : IEntityTypeConfiguration<OptionValue>
    {
        public void Configure(EntityTypeBuilder<OptionValue> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__OptionVa__3214EC07B1E91A46");

            entity.Property(e => e.CreatedName).HasMaxLength(100);
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.HexCode)
                .HasMaxLength(7)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedName).HasMaxLength(100);
            entity.Property(e => e.ModifiedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OptionType)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.OptionValue1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("OptionValue");
            entity.Property(e => e.RecordStatus).HasDefaultValue((byte)1);
            entity.Property(e => e.Status).HasDefaultValue((byte)1);
        }
    }
}
