using Microsoft.EntityFrameworkCore;
using Al_shifa_pharmacy.models;
namespace Al_shifa_pharmacy.data;

public class AppDbContext : DbContext
{

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }


    public DbSet<medicine> Medicines { get; set; }
    public DbSet<Batch> Batches { get; set; }
    public DbSet<Purchase> Purchases { get; set; }
    public DbSet<PurchaseItem> PurchaseItems { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<SaleItem> Salesitems { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SaleItem>().HasOne(s => s.Medicine).WithMany()
            .HasForeignKey(s => s.MedicineId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SaleItem>().HasOne(s => s.Batch).WithMany()
            .HasForeignKey(s => s.BatchId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PurchaseItem>().HasOne(p => p.Medicine).WithMany()
            .HasForeignKey(p => p.MedicineId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Purchase>().HasOne(p => p.Supplier).WithMany()
            .HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<User>().Property(u => u.Username).HasMaxLength(50);
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();


    }


}