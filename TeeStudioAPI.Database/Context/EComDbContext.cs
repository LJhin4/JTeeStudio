using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TeeStudioAPI.Database.Models;

namespace TeeStudioAPI.Database.Context;

public partial class EComDbContext : DbContext
{
    public EComDbContext()
    {
    }

    public EComDbContext(DbContextOptions<EComDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<UserAuthentication> UserAuthentications { get; set; }
    public virtual DbSet<Image> Images { get; set; }
    public virtual DbSet<Product> Products { get; set; }
    public virtual DbSet<ProductVariant> ProductVariants { get; set; }
    public virtual DbSet<OptionValue> OptionValues { get; set; }
    public virtual DbSet<UserDesign> UserDesigns { get; set; }
    public virtual DbSet<UserDesignElement> UserDesignElements { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EComDbContext).Assembly);
    }
}
