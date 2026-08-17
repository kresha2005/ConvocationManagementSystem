using ConvocationManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ConvocationManagementSystem.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Graduate> Graduates => Set<Graduate>();
    public DbSet<ConvocationEvent> ConvocationEvents => Set<ConvocationEvent>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Registration> Registrations => Set<Registration>();
}
