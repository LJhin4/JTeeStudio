using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TeeStudioAPI.Database.Models;

namespace TeeStudioAPI.Database.Configurations
{
    public class ImageConfiguration : IEntityTypeConfiguration<Image>
    {
        public void Configure(EntityTypeBuilder<Image> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__Images__3214EC0709DC0FF9");

            entity.Property(e => e.CreatedName).HasMaxLength(100);
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ModifiedName).HasMaxLength(100);
            entity.Property(e => e.ModifiedOn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Promt).HasColumnType("text");
            entity.Property(e => e.RecordStatus).HasDefaultValue((byte)1);
            entity.Property(e => e.StorageUrl).HasColumnType("text");
        }
    }
}
