using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Domain.Entites;
using Domain.Enum;
using MaterialCategoryEntity = Domain.Entites.MaterialCategory;

namespace Infrastruction.dbContext;

public class ApplicationDbContext : IdentityDbContext<Employee, IdentityRole<Guid>, Guid>
{
   
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Material> Materials { get; set; }
    public DbSet<MaterialCategoryEntity> MaterialCategories { get; set; }
    public DbSet<ProductMaterial> ProductMaterials { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<StockTransaction> StockTransactions { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<WorkOrder> WorkOrders { get; set; }
    public DbSet<Maintenance> Maintenance { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Report> Reports { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureProductMaterialRelationship(modelBuilder);

        // Configure enum conversions
        ConfigureEnumConversions(modelBuilder);

        // Configure Guid defaults
        ConfigureGuidDefaults(modelBuilder);

        // Configure indexes for better performance
        ConfigureIndexes(modelBuilder);

        // Configure decimal precision
        ConfigureDecimalPrecision(modelBuilder);

        // Configure Material -> MaterialCategory relationship
        ConfigureMaterialCategoryRelationship(modelBuilder);

        // Configure WorkOrder -> OrderItem relationship
        ConfigureWorkOrderRelationships(modelBuilder);

        // Configure cascade delete behaviors
        ConfigureCascadeDeletes(modelBuilder);

        // Configure default values and constraints
        ConfigureDefaultValues(modelBuilder);
    }

    /// <summary>
    /// Configures the relationship between Material and MaterialCategory.
    /// </summary>
    private void ConfigureMaterialCategoryRelationship(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Material>()
            .HasOne(m => m.Category)
            .WithMany(c => c.Materials)
            .HasForeignKey(m => m.CategoryId)
            .OnDelete(DeleteBehavior.Restrict); // Nuk lejohet fshirja e kategorisë nëse ka materiale

        // Index për CodePrefix në MaterialCategory për lookup më të shpejtë
        modelBuilder.Entity<MaterialCategoryEntity>()
            .HasIndex(mc => mc.CodePrefix)
            .IsUnique()
            .HasDatabaseName("IX_MaterialCategories_CodePrefix");
    }

    /// <summary>
    /// Configures WorkOrder relationships (OrderItem, Order, Department).
    /// </summary>
    private void ConfigureWorkOrderRelationships(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WorkOrder>()
            .HasOne(wo => wo.OrderItem)
            .WithMany() // OrderItem doesn't have WorkOrders collection (1:1 relationship)
            .HasForeignKey(wo => wo.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent deletion of OrderItem if WorkOrder exists
    }

    /// <summary>
    /// Configures the many-to-many relationship between Products and Materials.
    /// </summary>
    private void ConfigureProductMaterialRelationship(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductMaterial>()
            .HasKey(pm => pm.Id);

        modelBuilder.Entity<ProductMaterial>()
            .HasOne(pm => pm.Product)
            .WithMany(p => p.ProductMaterials)
            .HasForeignKey(pm => pm.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductMaterial>()
            .HasOne(pm => pm.Material)
            .WithMany(m => m.ProductMaterials)
            .HasForeignKey(pm => pm.MaterialId)
            .OnDelete(DeleteBehavior.Cascade);

        // Ensure unique combination of ProductId and MaterialId
        modelBuilder.Entity<ProductMaterial>()
            .HasIndex(pm => new { pm.ProductId, pm.MaterialId })
            .IsUnique()
            .HasDatabaseName("IX_ProductMaterials_ProductId_MaterialId");
    }

    /// <summary>
    /// Configures enum to string conversions for database storage.
    /// </summary>
    private void ConfigureEnumConversions(ModelBuilder modelBuilder)
    {
        // Store enums as integers in the database
        modelBuilder.Entity<Order>()
            .Property(o => o.Status)
            .HasConversion<int>();

        modelBuilder.Entity<WorkOrder>()
            .Property(wo => wo.Status)
            .HasConversion<int>();

        modelBuilder.Entity<StockTransaction>()
            .Property(st => st.TransactionType)
            .HasConversion<int>();

        modelBuilder.Entity<Product>()
            .Property(p => p.GlassType)
            .HasConversion<int?>();
    }

    private void ConfigureGuidDefaults(ModelBuilder modelBuilder)
    {
        // Configure Guid ID defaults for SQL Server (NEWID() generates a new GUID)
        // Note: We're using application-level defaults (= Guid.NewGuid()) which works well
        // but we can also add database-level defaults for consistency

        // Employee ID is handled by Identity (Guid), but we can configure CreatedAt
        modelBuilder.Entity<Employee>()
            .Property(e => e.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<Customer>()
            .Property(c => c.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<Product>()
            .Property(p => p.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<Material>()
            .Property(m => m.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<ProductMaterial>()
            .Property(pm => pm.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<Order>()
            .Property(o => o.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<StockTransaction>()
            .Property(st => st.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<Invoice>()
            .Property(i => i.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<Department>()
            .Property(d => d.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<WorkOrder>()
            .Property(wo => wo.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<Maintenance>()
            .Property(m => m.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<AuditLog>()
            .Property(al => al.Id)
            .HasDefaultValueSql("NEWID()");

        modelBuilder.Entity<Report>()
            .Property(r => r.Id)
            .HasDefaultValueSql("NEWID()");
    }

    private void ConfigureIndexes(ModelBuilder modelBuilder)
    {
        // Employee indexes
        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Email)
            .HasDatabaseName("IX_Employees_Email");

        // Customer indexes
        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Email)
            .HasDatabaseName("IX_Customers_Email");

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Name)
            .HasDatabaseName("IX_Customers_Name");

        // Product indexes
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Code)
            .IsUnique()
            .HasDatabaseName("IX_Products_Code");

        // Material indexes
        modelBuilder.Entity<Material>()
            .HasIndex(m => m.Code)
            .IsUnique()
            .HasDatabaseName("IX_Materials_Code");

        // Order indexes
        modelBuilder.Entity<Order>()
            .HasIndex(o => o.OrderNumber)
            .IsUnique()
            .HasDatabaseName("IX_Orders_OrderNumber");

        modelBuilder.Entity<Order>()
            .HasIndex(o => o.OrderDate)
            .HasDatabaseName("IX_Orders_OrderDate");

        modelBuilder.Entity<Order>()
            .HasIndex(o => o.Status)
            .HasDatabaseName("IX_Orders_Status");

        // Invoice indexes
        modelBuilder.Entity<Invoice>()
            .HasIndex(i => i.InvoiceNumber)
            .IsUnique()
            .HasDatabaseName("IX_Invoices_InvoiceNumber");

        // WorkOrder indexes
        modelBuilder.Entity<WorkOrder>()
            .HasIndex(wo => wo.WorkOrderNumber)
            .IsUnique()
            .HasDatabaseName("IX_WorkOrders_WorkOrderNumber");

        // StockTransaction indexes
        modelBuilder.Entity<StockTransaction>()
            .HasIndex(st => st.TransactionNumber)
            .HasDatabaseName("IX_StockTransactions_TransactionNumber");

        modelBuilder.Entity<StockTransaction>()
            .HasIndex(st => st.TransactionDate)
            .HasDatabaseName("IX_StockTransactions_TransactionDate");

        // AuditLog indexes
        modelBuilder.Entity<AuditLog>()
            .HasIndex(al => al.Timestamp)
            .HasDatabaseName("IX_AuditLogs_Timestamp");

        modelBuilder.Entity<AuditLog>()
            .HasIndex(al => new { al.EntityName, al.EntityId })
            .HasDatabaseName("IX_AuditLogs_EntityName_EntityId");
    }

    private void ConfigureDecimalPrecision(ModelBuilder modelBuilder)
    {
        // This is handled via [Column(TypeName = "decimal(18,2)")] attributes
        // but we can add additional Fluent API configurations if needed
    }

    private void ConfigureCascadeDeletes(ModelBuilder modelBuilder)
    {
        // Order -> OrderItems: Cascade delete
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // Order -> Invoices: Restrict delete (prevent deletion if invoices exist)
        modelBuilder.Entity<Invoice>()
            .HasOne(i => i.Order)
            .WithMany(o => o.Invoices)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Customer -> Orders: Restrict delete
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Customer -> Invoices: Restrict delete
        modelBuilder.Entity<Invoice>()
            .HasOne(i => i.Customer)
            .WithMany(c => c.Invoices)
            .HasForeignKey(i => i.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Department -> WorkOrders: Restrict delete
        modelBuilder.Entity<WorkOrder>()
            .HasOne(wo => wo.Department)
            .WithMany(d => d.WorkOrders)
            .HasForeignKey(wo => wo.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order -> WorkOrders: Restrict delete
        modelBuilder.Entity<WorkOrder>()
            .HasOne(wo => wo.Order)
            .WithMany(o => o.WorkOrders)
            .HasForeignKey(wo => wo.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        // Product -> OrderItems: Restrict delete
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Product -> StockTransactions: Set null on delete
        modelBuilder.Entity<StockTransaction>()
            .HasOne(st => st.Product)
            .WithMany(p => p.StockTransactions)
            .HasForeignKey(st => st.ProductId)
            .OnDelete(DeleteBehavior.SetNull);

        // Material -> StockTransactions: Set null on delete
        modelBuilder.Entity<StockTransaction>()
            .HasOne(st => st.Material)
            .WithMany(m => m.StockTransactions)
            .HasForeignKey(st => st.MaterialId)
            .OnDelete(DeleteBehavior.SetNull);
    }

    private void ConfigureDefaultValues(ModelBuilder modelBuilder)
    {
        // Set default values for dates
        modelBuilder.Entity<Employee>()
            .Property(e => e.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<Customer>()
            .Property(c => c.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<Product>()
            .Property(p => p.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<Material>()
            .Property(m => m.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<Order>()
            .Property(o => o.CreatedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        modelBuilder.Entity<Order>()
            .Property(o => o.OrderDate)
            .HasDefaultValueSql("GETUTCDATE()");

        // Ensure StockTransaction has either ProductId or MaterialId (but not both or neither)
        modelBuilder.Entity<StockTransaction>()
            .HasCheckConstraint("CK_StockTransaction_ProductOrMaterial",
                "([ProductId] IS NOT NULL AND [MaterialId] IS NULL) OR ([ProductId] IS NULL AND [MaterialId] IS NOT NULL)");
    }
}
