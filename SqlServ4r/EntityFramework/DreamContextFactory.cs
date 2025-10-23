using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SqlServ4r.EntityFramework
{
    public class DreamContextFactory : IDesignTimeDbContextFactory<DreamContext>
    {
        public DreamContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<DreamContext>();
            
            // Replace this connection string with your actual connection string
            // This is only used at design time for migrations
            optionsBuilder.UseMySql(
                "Server=206.189.147.187;Port=3306;Database=qcadmin;User=qcadmin;Password=PatXf6DYj2rb8N7L;Convert Zero Datetime=True;Allow Zero Datetime=True;GuidFormat=Char36;SslMode=None;CharSet=utf8mb4;",
                new MySqlServerVersion(new Version(8, 0, 32))
            );

            return new DreamContext(optionsBuilder.Options);
        }
    }
} 