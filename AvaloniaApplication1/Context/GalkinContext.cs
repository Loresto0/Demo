using System;
using System.Collections.Generic;
using AvaloniaApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace AvaloniaApplication1.Context;

public partial class GalkinContext : DbContext
{
    public GalkinContext()
    {
    }

    public GalkinContext(DbContextOptions<GalkinContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=192.168.2.18; Username=galkin; Database=galkin; Password=12894");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.Idmanufacturer).HasName("manufacturer_pk");

            entity.ToTable("manufacturer");

            entity.Property(e => e.Idmanufacturer).HasColumnName("idmanufacturer");
            entity.Property(e => e.Namemanufacturer).HasColumnName("namemanufacturer");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Idproduct).HasName("product_pk");

            entity.ToTable("product");

            entity.Property(e => e.Idproduct).HasColumnName("idproduct");
            entity.Property(e => e.Dateproduction)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("dateproduction");
            entity.Property(e => e.Idmanufacturer).HasColumnName("idmanufacturer");
            entity.Property(e => e.Nameproduct).HasColumnName("nameproduct");

            entity.HasOne(d => d.IdmanufacturerNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Idmanufacturer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("product_manufacturer_fk");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Idrole).HasName("role_pk");

            entity.ToTable("Role");

            entity.Property(e => e.Idrole).HasColumnName("idrole");
            entity.Property(e => e.Namerole).HasColumnName("namerole");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Iduser).HasName("user_pk");

            entity.ToTable("User");

            entity.Property(e => e.Iduser).HasColumnName("iduser");
            entity.Property(e => e.Idrole).HasColumnName("idrole");
            entity.Property(e => e.Login).HasColumnName("login");
            entity.Property(e => e.Nameuser).HasColumnName("nameuser");

            entity.HasOne(d => d.IdroleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.Idrole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("user_role_fk");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
