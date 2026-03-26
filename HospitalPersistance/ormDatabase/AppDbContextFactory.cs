using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LabISS.repository.ormDatabase;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlite("Data Source=C:\\Users\\Asus\\OneDrive\\Desktop\\anul II\\Semestrul II\\ISS\\hospital.db"); 

        return new AppDbContext(optionsBuilder.Options);
    }
}