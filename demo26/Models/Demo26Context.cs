using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace demo26.Models;

public partial class Demo26Context : DbContext
{
    public Demo26Context()
    {
    }

    public Demo26Context(DbContextOptions<Demo26Context> options)
        : base(options)
    {
    }

    public virtual DbSet<MaterialType> MaterialTypes { get; set; }

    public virtual DbSet<Partner> Partners { get; set; }

    public virtual DbSet<PartnerProduct> PartnerProducts { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductType> ProductTypes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-U7H675S;Initial Catalog=demo26;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MaterialType>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("material_type");

            entity.Property(e => e.Brak)
                .HasColumnType("numeric(10, 4)")
                .HasColumnName("brak");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.HasOne(d => d.NameNavigation).WithMany()
                .HasForeignKey(d => d.Name)
                .HasConstraintName("FK__material_t__name__5441852A");
        });

        modelBuilder.Entity<Partner>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("PK__partners__72E12F1A35CB1325");

            entity.ToTable("partners");

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.Adress)
                .HasMaxLength(150)
                .HasColumnName("adress");
            entity.Property(e => e.Director)
                .HasMaxLength(80)
                .HasColumnName("director");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.Inn)
                .HasMaxLength(20)
                .HasColumnName("inn");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.Reiting).HasColumnName("reiting");
            entity.Property(e => e.Type)
                .HasMaxLength(5)
                .HasColumnName("type");
        });

        modelBuilder.Entity<PartnerProduct>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("partner_product");

            entity.Property(e => e.Count).HasColumnName("count");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.Nameofpartner)
                .HasMaxLength(50)
                .HasColumnName("nameofpartner");
            entity.Property(e => e.Nameofproduct)
                .HasMaxLength(100)
                .HasColumnName("nameofproduct");

            entity.HasOne(d => d.NameofpartnerNavigation).WithMany()
                .HasForeignKey(d => d.Nameofpartner)
                .HasConstraintName("FK__partner_p__nameo__52593CB8");

            entity.HasOne(d => d.NameofproductNavigation).WithMany()
                .HasForeignKey(d => d.Nameofproduct)
                .HasConstraintName("FK__partner_p__nameo__5165187F");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("PK__products__72E12F1A1EC3B084");

            entity.ToTable("products");

            entity.HasIndex(e => e.Article, "UQ__products__8D48A899F5A28FF2").IsUnique();

            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Article)
                .HasMaxLength(20)
                .HasColumnName("article");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.MinPrice)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("min_price");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");

            entity.HasOne(d => d.TypeNavigation).WithMany(p => p.Products)
                .HasForeignKey(d => d.Type)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__products__type__4D94879B");
        });

        modelBuilder.Entity<ProductType>(entity =>
        {
            entity.HasKey(e => e.Type).HasName("PK__product___E3F85249AE98AFF9");

            entity.ToTable("product_type");

            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd()
                .HasColumnName("id");
            entity.Property(e => e.Koef)
                .HasColumnType("numeric(10, 2)")
                .HasColumnName("koef");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
