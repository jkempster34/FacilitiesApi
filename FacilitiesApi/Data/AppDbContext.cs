using FacilitiesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FacilitiesApi.Data;

public class AppDbContext : DbContext
{
    public DbSet<Lender> Lenders => Set<Lender>();
    public DbSet<Facility> Facilities => Set<Facility>();
    // This represents our db tables, we will access the records
    // through these properties.

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
}
