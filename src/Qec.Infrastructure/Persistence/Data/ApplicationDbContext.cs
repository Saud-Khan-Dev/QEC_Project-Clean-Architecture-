using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Infrastructure.Persistence.EntityConfiguration;

namespace Qec.Infrastructure.Persistence.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  
  public DbSet<User> Users { get; set; } = null!;
  public DbSet<Admin> Admins { get; set; } = null!;
  public DbSet<Faculty> Faculties { get; set; } = null!;
  public DbSet<Student> Students { get; set; } = null!;

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
    modelBuilder.ApplyConfiguration(new AdminEntityConfiguration());
    modelBuilder.ApplyConfiguration(new FacultyEntityConfiguration());
    modelBuilder.ApplyConfiguration(new StudentEntityConfiguration());

  }
}

