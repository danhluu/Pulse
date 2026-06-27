using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Pulse.Infrastructure.Data;

public class PulseDbContextFactory : IDesignTimeDbContextFactory<PulseDbContext>
{
    public PulseDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PulseDbContext>();
        optionsBuilder.UseSqlite("Data Source=pulse.db");

        return new PulseDbContext(optionsBuilder.Options);
    }
}
