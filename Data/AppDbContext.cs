using Microsoft.EntityFrameworkCore;
using UserCadastroApiInMemory.Models;

namespace UserCadastroApiInMemory.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Email como "chave de negócio" única para GET/PUT/PATCH/DELETE por e-mail
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
