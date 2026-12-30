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
}