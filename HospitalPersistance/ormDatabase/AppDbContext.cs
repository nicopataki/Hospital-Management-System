
using HospitalModel;
using Microsoft.EntityFrameworkCore;

namespace LabISS.repository.ormDatabase;

public class AppDbContext : DbContext
{
    public DbSet<Drug> Drugs { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<HospitalModel.Admin> Admins { get; set; }
    public DbSet<HospitalModel.Section> Sections { get; set; }
    public DbSet<HospitalModel.Pharmacy> Pharmacies { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    /*protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=hospital.db");*/
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>()
            .Property(o => o.Status)
            .HasConversion<string>(); // stochează enum ca string ("Pending", etc.)
    }
}
