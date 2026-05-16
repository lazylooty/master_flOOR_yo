using System;
using System.Collections.Generic;
using master_floor_api.Models;
using Microsoft.EntityFrameworkCore;

namespace master_floor_api;

public partial class MasterFloor1Context : DbContext
{
    public MasterFloor1Context()
    {
    }

    public MasterFloor1Context(DbContextOptions<MasterFloor1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Addresses { get; set; }

    public virtual DbSet<MaterialType> MaterialTypes { get; set; }

    public virtual DbSet<Partner> Partners { get; set; }

    public virtual DbSet<PartnerProduct> PartnerProducts { get; set; }

    public virtual DbSet<PartnerType> PartnerTypes { get; set; }
    
    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductsType> ProductsTypes { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.AddressId).HasName("address_pkey");

            entity.ToTable("address");

            entity.Property(e => e.AddressId).HasColumnName("address_id");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .HasColumnName("city");
            entity.Property(e => e.House)
                .HasMaxLength(10)
                .HasColumnName("house");
            entity.Property(e => e.Index)
                .HasMaxLength(6)
                .HasColumnName("index");
            entity.Property(e => e.Region)
                .HasMaxLength(100)
                .HasColumnName("region");
            entity.Property(e => e.Street)
                .HasMaxLength(150)
                .HasColumnName("street");
        });

        modelBuilder.Entity<MaterialType>(entity =>
        {
            entity.HasKey(e => e.MaterialTypeId).HasName("material_type_pkey");

            entity.ToTable("material_type");

            entity.Property(e => e.MaterialTypeId).HasColumnName("material_type_id");
            entity.Property(e => e.MaterialTypeName)
                .HasMaxLength(25)
                .HasColumnName("material_type_name");
            entity.Property(e => e.PercentReject)
                .HasPrecision(4, 2)
                .HasColumnName("percent_reject");
        });

        modelBuilder.Entity<Partner>(entity =>
        {
            entity.HasKey(e => e.PartnerId).HasName("partners_pkey");

            entity.ToTable("partners");

            entity.Property(e => e.PartnerId).HasColumnName("partner_id");
            entity.Property(e => e.AddressId).HasColumnName("address_id");
            entity.Property(e => e.DirectorFirstName)
                .HasMaxLength(50)
                .HasColumnName("director_first_name");
            entity.Property(e => e.DirectorLastName)
                .HasMaxLength(50)
                .HasColumnName("director_last_name");
            entity.Property(e => e.DirectorPatronymic)
                .HasMaxLength(50)
                .HasColumnName("director_patronymic");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Inn)
                .HasMaxLength(12)
                .HasColumnName("inn");
            entity.Property(e => e.PartnerName)
                .HasMaxLength(50)
                .HasColumnName("partner_name");
            entity.Property(e => e.PartnerTypeId).HasColumnName("partner_type_id");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.Rating).HasColumnName("rating");

            entity.HasOne(d => d.Address).WithMany(p => p.Partners)
                .HasForeignKey(d => d.AddressId)
                .HasConstraintName("partners_address_id_fkey");

            entity.HasOne(d => d.PartnerType).WithMany(p => p.Partners)
                .HasForeignKey(d => d.PartnerTypeId)
                .HasConstraintName("partners_partner_type_id_fkey");
        });

        modelBuilder.Entity<PartnerProduct>(entity =>
        {
            entity.HasKey(e => e.PartnerProductsId).HasName("partner_products_pkey");

            entity.ToTable("partner_products");

            entity.Property(e => e.PartnerProductsId).HasColumnName("partner_products_id");
            entity.Property(e => e.DateSale).HasColumnName("date_sale");
            entity.Property(e => e.PartnerId).HasColumnName("partner_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.QuantityProduct).HasColumnName("quantity_product");

            entity.HasOne(d => d.Partner).WithMany(p => p.PartnerProducts)
                .HasForeignKey(d => d.PartnerId)
                .HasConstraintName("partner_products_partner_id_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.PartnerProducts)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("partner_products_product_id_fkey");
        });

        modelBuilder.Entity<PartnerType>(entity =>
        {
            entity.HasKey(e => e.PartnerTypeId).HasName("partner_type_pkey");

            entity.ToTable("partner_type");

            entity.Property(e => e.PartnerTypeId).HasColumnName("partner_type_id");
            entity.Property(e => e.TypeName)
                .HasMaxLength(10)
                .HasColumnName("type_name");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("products_pkey");

            entity.ToTable("products");

            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.ArticleNumber).HasColumnName("article_number");
            entity.Property(e => e.MaterialTypeId).HasColumnName("material_type_id");
            entity.Property(e => e.MinPrice)
                .HasPrecision(10, 2)
                .HasColumnName("min_price");
            entity.Property(e => e.ProductName)
                .HasMaxLength(120)
                .HasColumnName("product_name");
            entity.Property(e => e.ProductTypeId).HasColumnName("product_type_id");

            entity.HasOne(d => d.MaterialType).WithMany(p => p.Products)
                .HasForeignKey(d => d.MaterialTypeId)
                .HasConstraintName("products_material_type_id_fkey");

            entity.HasOne(d => d.ProductType).WithMany(p => p.Products)
                .HasForeignKey(d => d.ProductTypeId)
                .HasConstraintName("products_product_type_id_fkey");
        });

        modelBuilder.Entity<ProductsType>(entity =>
        {
            entity.HasKey(e => e.ProductTypeId).HasName("products_type_pkey");

            entity.ToTable("products_type");

            entity.Property(e => e.ProductTypeId).HasColumnName("product_type_id");
            entity.Property(e => e.ProductTypeCoefficient)
                .HasPrecision(10, 2)
                .HasColumnName("product_type_coefficient");
            entity.Property(e => e.ProductTypeName)
                .HasMaxLength(150)
                .HasColumnName("product_type_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
