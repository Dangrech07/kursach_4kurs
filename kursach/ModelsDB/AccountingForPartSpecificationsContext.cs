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

    public virtual DbSet<Warehouse> Warehouses { get; set; }

    public virtual DbSet<WarehouseStock> WarehouseStocks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost; Database=AccountingForPartSpecifications; Trusted_Connection=True; Encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CompositionOfDetail>(entity =>
        {
            entity.HasKey(e => e.IdDetail);

            entity.Property(e => e.IdDetail).ValueGeneratedNever();

            entity.HasOne(d => d.IdDetailNavigation).WithOne(p => p.CompositionOfDetail)
                .HasForeignKey<CompositionOfDetail>(d => d.IdDetail)
                .HasConstraintName("FK_Comp_Details");
        });

        modelBuilder.Entity<Detail>(entity =>
        {
            entity.HasKey(e => e.IdDetail);

            entity.HasIndex(e => e.Code, "UQ_Details_Code").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsPurchased)
                .HasMaxLength(50)
                .HasDefaultValueSql("((1))");
            entity.Property(e => e.IsPurchasedBit).HasDefaultValue(true);
            entity.Property(e => e.NameDetail).HasMaxLength(200);
            entity.Property(e => e.Unit)
                .HasMaxLength(20)
                .HasDefaultValue("шт");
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

            entity.HasIndex(e => e.Status, "IX_Orders_Status");

            entity.Property(e => e.DateCompleted).HasColumnType("datetime");
            entity.Property(e => e.DateCreated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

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
            entity.HasKey(e => new { e.IdOrder, e.IdComponentDetail });

            entity.HasOne(d => d.IdComponentDetailNavigation).WithMany(p => p.ProductionOrderComponents)
                .HasForeignKey(d => d.IdComponentDetail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_POC_Component");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.ProductionOrderComponents)
                .HasForeignKey(d => d.IdOrder)
                .HasConstraintName("FK_POC_Order");
        });

        modelBuilder.Entity<Specification>(entity =>
        {
            entity.HasKey(e => e.IdSpecification);

            entity.ToTable(tb => tb.HasTrigger("trg_Specifications_NoCycle"));

            entity.HasIndex(e => e.IdParentDetail, "IX_Specifications_Parent");

            entity.HasIndex(e => new { e.IdParentDetail, e.IdComponentDetail }, "UQ_Spec").IsUnique();

            entity.HasOne(d => d.IdParentDetailNavigation).WithMany(p => p.Specifications)
                .HasForeignKey(d => d.IdParentDetail)
                .HasConstraintName("FK_Spec_Parent");
        });

        modelBuilder.Entity<Transfer>(entity =>
        {
            entity.HasKey(e => e.IdConversion);

            entity.ToTable(tb =>
                {
                    tb.HasTrigger("trg_Transfers_ApplyStock");
                    tb.HasTrigger("trg_Transfers_ApplyToStock");
                });

            entity.HasIndex(e => e.DateOfTransfer, "IX_Transfers_DateOfTransfer");

            entity.HasIndex(e => e.IdDetail, "IX_Transfers_IdDetail");

            entity.Property(e => e.Comment).HasMaxLength(500);
            entity.Property(e => e.DateOfTransfer)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdDetailNavigation).WithMany(p => p.Transfers)
                .HasForeignKey(d => d.IdDetail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfers_Details");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Transfers)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transfers_Users");

            entity.HasOne(d => d.IdWarehouseFromNavigation).WithMany(p => p.TransferIdWarehouseFromNavigations)
                .HasForeignKey(d => d.IdWarehouseFrom)
                .HasConstraintName("FK_Transfers_WhFrom");

            entity.HasOne(d => d.IdWarehouseToNavigation).WithMany(p => p.TransferIdWarehouseToNavigations)
                .HasForeignKey(d => d.IdWarehouseTo)
                .HasConstraintName("FK_Transfers_WhTo");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Login, "UQ_Users_Login").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Login).HasMaxLength(50);
            entity.Property(e => e.MiddleName).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(50);

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.Role)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_UserRole");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.IdRole);

            entity.ToTable("UserRole");

            entity.HasIndex(e => e.NameRole, "UQ_UserRole_NameRole").IsUnique();

            entity.Property(e => e.NameRole).HasMaxLength(100);
        });

        modelBuilder.Entity<Warehouse>(entity =>
        {
            entity.HasKey(e => e.IdWarehouse);

            entity.HasIndex(e => e.NameWarehouse, "UQ_Warehouses_Name").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.NameWarehouse).HasMaxLength(200);
        });

        modelBuilder.Entity<WarehouseStock>(entity =>
        {
            entity.HasKey(e => new { e.IdDetail, e.IdWarehouse });

            entity.ToTable("WarehouseStock", tb => tb.HasTrigger("trg_WarehouseStock_Touch"));

            entity.Property(e => e.LastUpdate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdDetailNavigation).WithMany(p => p.WarehouseStocks)
                .HasForeignKey(d => d.IdDetail)
                .HasConstraintName("FK_Stock_Details");

            entity.HasOne(d => d.IdWarehouseNavigation).WithMany(p => p.WarehouseStocks)
                .HasForeignKey(d => d.IdWarehouse)
                .HasConstraintName("FK_Stock_Warehouses");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
