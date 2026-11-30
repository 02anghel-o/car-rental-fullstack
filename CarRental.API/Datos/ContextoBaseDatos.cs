using CarRental.API.Entidades;
using Microsoft.EntityFrameworkCore;

namespace CarRental.API.Datos;

public class ContextoBaseDatos : DbContext
{
    public ContextoBaseDatos(DbContextOptions<ContextoBaseDatos> opciones) : base(opciones)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Vehiculo> Vehiculos => Set<Vehiculo>();
    public DbSet<Alquiler> Alquileres => Set<Alquiler>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entidad =>
        {
            entidad.HasIndex(u => u.Correo).IsUnique();
        });

        modelBuilder.Entity<Vehiculo>(entidad =>
        {
            entidad.HasIndex(v => v.Placa).IsUnique();
            entidad.Property(v => v.TarifaDiaria).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Alquiler>(entidad =>
        {
            entidad.Property(a => a.MontoTotal).HasPrecision(10, 2);

            entidad.HasOne(a => a.Usuario)
                   .WithMany(u => u.Alquileres)
                   .HasForeignKey(a => a.UsuarioId)
                   .OnDelete(DeleteBehavior.Restrict);

            entidad.HasOne(a => a.Vehiculo)
                   .WithMany(v => v.Alquileres)
                   .HasForeignKey(a => a.VehiculoId)
                   .OnDelete(DeleteBehavior.Restrict);
        });
    }
}