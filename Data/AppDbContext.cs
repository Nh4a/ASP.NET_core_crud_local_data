using api2_sql_server.models;
using Microsoft.EntityFrameworkCore;

namespace api2_sql_server.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions options) : base (options) { }

        public DbSet <Product> Products { get; set; }


    }


}
