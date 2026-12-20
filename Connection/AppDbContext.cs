namespace proyecto5.Connection;

using Microsoft.EntityFrameworkCore;
using proyecto5.Models;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Auto> Autos => Set<Auto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Alquiler> Alquileres => Set<Alquiler>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Auto>(e =>
        {
            e.ToTable("Auto");
            e.Property(a => a.Marca).IsRequired();
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("Clientes");
            e.Property(c => c.Nombre).IsRequired();
            e.Property(c => c.Licencia).IsRequired();
            e.Property(c => c.Telefono).IsRequired();
            e.HasIndex(c => c.Licencia).IsUnique();
        });

        modelBuilder.Entity<Alquiler>(e =>
        {
            e.ToTable("Alquiler", t => t.HasCheckConstraint("CK_Alquiler_Precio", "Precio >= 0"));
            e.Property(a => a.FechaInicio).IsRequired();

            e.HasOne<Cliente>()
                .WithMany()
                .HasForeignKey(a => a.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<Auto>()
                .WithMany()
                .HasForeignKey(a => a.AutoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
