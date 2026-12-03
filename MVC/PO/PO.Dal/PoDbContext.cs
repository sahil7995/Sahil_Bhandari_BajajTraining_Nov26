using Microsoft.EntityFrameworkCore;
using PO.Entities;

namespace PO.Dal;

public class PODbContext : DbContext
{

    public PODbContext()
    {
        
    }

    public PODbContext(DbContextOptions<PODbContext> options) : base(options)
    {

    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("server=LAPTOP-01CAJ9DT\\SQLEXPRESS;Database=EfCorePoDb;Integrated security=True;Encrypt=True;Trust Server Certificate=True" );
        }
    }


}
