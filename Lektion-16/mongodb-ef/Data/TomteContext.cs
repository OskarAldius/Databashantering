using Microsoft.EntityFrameworkCore;
using mongodb_ef.Entities;

namespace mongodb_ef.Data;

public class TomteContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Customer> Customers { get; set; }
}
