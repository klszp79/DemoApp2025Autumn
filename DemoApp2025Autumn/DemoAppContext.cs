using DemoApp2025Autumn.Shared;
using Microsoft.EntityFrameworkCore;

namespace DemoApp2025Autumn.App;

public class DemoAppContext : DbContext
{
    public DemoAppContext(DbContextOptions<DemoAppContext> options)
        : base(options)
    {
    }
    
    public DbSet<Person> People { get; set; }
    
    public DbSet<Item> Items { get; set; }
}