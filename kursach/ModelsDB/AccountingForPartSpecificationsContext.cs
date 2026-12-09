using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace kursach.ModelsDB;

public partial class AccountingForPartSpecificationsContext : DbContext
{
    public AccountingForPartSpecificationsContext()
    {
    }

    public AccountingForPartSpecificationsContext(DbContextOptions<AccountingForPartSpecificationsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CompositionOfDetail> CompositionOfDetails { get; set; }

    public virtual DbSet<Detail> Details { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<ProductionOrder> ProductionOrders { get; set; }

    public virtual DbSet<ProductionOrderComponent> ProductionOrderComponents { get; set; }

    public virtual DbSet<Specification> Specifications { get; set; }

    public virtual DbSet<Transfer> Transfers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<VwCompositionOfDetail> VwCompositionOfDetails { get; set; }

    public virtual DbSet<VwProductionOrder> VwProductionOrders { get; set; }

    public virtual DbSet<VwSpecification> VwSpecifications { get; set; }

    public virtual DbSet<VwWarehouseStock> VwWarehouseStocks { get; set; }

    public virtual DbSet<Warehouse> Warehouses { get; set; }

    public virtual DbSet<WarehouseStock> WarehouseStocks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost; Database=AccountingForPartSpecifications; User=исп-44; Password=1234567890; Encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompositionOfDetail>(entity =>
        {
            entity.HasKey(e => e.Code);
            entity.Property(e => e.IdDetail).ValueGeneratedOnAdd();
            entity.Property(e => e.Aluminum).HasDefaultValue(false);
            entity.Property(e => e.Brass).HasDefaultValue(false);
            entity.Property(e => e.Bronze).HasDefaultValue(false);
            entity.Property(e => e.CastIron).HasDefaultValue(false);
            entity.Property(e => e.Copper).HasDefaultValue(false);

            entity.Property(e => e.Steel).HasDefaultValue(false);

            entity.HasOne(d => d.IdDetail).WithOne(p => p.CompositionOfDetail)
                .HasForeignKey<CompositionOfDetail>(d => d.IdDetail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CompositionOfDetails_Details");
        });

        modelBuilder.Entity<Detail>(entity =>
        {
            entity.HasKey(e => e.IdDetail);

            entity.Property(e => e.IsPurchased).HasDefaultValueSql("((1))");
            entity.Property(e => e.Unit).HasDefaultValue("шт");

            entity.HasOne(d => d.CodeNavigation).WithMany(p => p.Details)
                .HasForeignKey(d => d.Code)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Details_CompositionOfDetails");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.HasKey(e => e.Status);

            entity.ToTable("OrderStatus");

            entity.HasIndex(e => e.NameStatus, "UQ_OrderStatus_Name").IsUnique();

            entity.Property(e => e.NameStatus).HasMaxLength(50);
        });

        modelBuilder.Entity<ProductionOrder>(entity =>
        {
            entity.HasKey(e => e.IdOrder);

            entity.Property(e => e.DateCompleted).HasColumnType("datetime");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasDefaultValueSql("((0))");

            entity.HasOne(d => d.IdDetailNavigation).WithMany(p => p.ProductionOrders)
                .HasForeignKey(d => d.IdDetail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Details");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.ProductionOrders)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Users");

            entity.HasOne(d => d.IdWarehouseToNavigation).WithMany(p => p.ProductionOrders)
                .HasForeignKey(d => d.IdWarehouseTo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Warehouse");

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.ProductionOrders)
                .HasForeignKey(d => d.Status)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Orders_Status");
        });

        modelBuilder.Entity<ProductionOrderComponent>(entity =>
        {
            entity.HasKey(e => e.IdComponentDetail).HasName("PK_ProductionOrderComponents_1");

            entity.Property(e => e.IdComponentDetail).ValueGeneratedOnAdd();

            entity.HasOne(d => d.IdComponentDetailNavigation).WithOne(p => p.ProductionOrderComponent)
                .HasForeignKey<ProductionOrderComponent>(d => d.IdComponentDetail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_POC_Component");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.ProductionOrderComponents)
                .HasForeignKey(d => d.IdOrder)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_POC_Order");
        });

        modelBuilder.Entity<Specification>(entity =>
        {
            entity.HasKey(e => e.IdSpecification);

            entity.HasIndex(e => e.IdParentDetail, "IX_Specifications_Parent");

            entity.HasIndex(e => new { e.IdParentDetail, e.IdComponentDetail }, "UQ_Spec").IsUnique();

            entity.HasOne(d => d.IdComponentDetailNavigation).WithMany(p => p.SpecificationIdComponentDetailNavigations)
                .HasForeignKey(d => d.IdComponentDetail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Spec_Component");

            entity.HasOne(d => d.IdParentDetailNavigation).WithMany(p => p.SpecificationIdParentDetailNavigations)
                .HasForeignKey(d => d.IdParentDetail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Spec_Parent");
        });

        modelBuilder.Entity<Transfer>(entity =>
        {
            entity.HasKey(e => e.IdСonversion);

            entity.HasIndex(e => e.DateOfTransfer, "IX_Transfers_DateOfTransfer");

            entity.Property(e => e.IdСonversion).ValueGeneratedNever();
            entity.Property(e => e.DateOfTransfer)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Transfers)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfers_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.DateOfBirth).HasColumnType("datetime");

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.Role)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_UserRole");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.IdRole);

            entity.ToTable("UserRole");
        });

        modelBuilder.Entity<VwCompositionOfDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_CompositionOfDetails");

            entity.Property(e => e.НазваниеДетали).HasColumnName("Название детали");
        });

        modelBuilder.Entity<VwProductionOrder>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ProductionOrders");

            entity.Property(e => e.ДатаЗавершения)
                .HasColumnType("datetime")
                .HasColumnName("Дата завершения");
            entity.Property(e => e.ДатаСоздания)
                .HasColumnType("datetime")
                .HasColumnName("Дата создания");
            entity.Property(e => e.Склад).HasMaxLength(200);
            entity.Property(e => e.Статус).HasMaxLength(50);
        });

        modelBuilder.Entity<VwSpecification>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Specifications");

            entity.Property(e => e.РодительскаяДеталь).HasColumnName("Родительская деталь");
        });

        modelBuilder.Entity<VwWarehouseStock>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_WarehouseStock");

            entity.Property(e => e.ПоследнееИзменение)
                .HasColumnType("datetime")
                .HasColumnName("Последнее изменение");
            entity.Property(e => e.Склад).HasMaxLength(200);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.HasKey(e => e.IdWarehouse);

            entity.HasIndex(e => e.NameWarehouse, "UQ_Warehouses_Name").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.NameWarehouse).HasMaxLength(200);
        });

        modelBuilder.Entity<WarehouseStock>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("WarehouseStock");

            entity.Property(e => e.LastUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdDetailNavigation).WithMany()
                .HasForeignKey(d => d.IdDetail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stock_Details");

            entity.HasOne(d => d.IdWarehouseNavigation).WithMany()
                .HasForeignKey(d => d.IdWarehouse)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Stock_Warehouses");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
