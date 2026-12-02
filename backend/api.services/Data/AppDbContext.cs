using api.models.Entities;
using Microsoft.EntityFrameworkCore;

namespace api.services.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Tarea> Tareas => Set<Tarea>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.Property(u => u.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(u => u.Email).IsRequired().HasMaxLength(254);
            entity.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Tarea>(entity =>
        {
            entity.Property(t => t.Titulo).IsRequired().HasMaxLength(150);
            entity.Property(t => t.Descripcion).IsRequired().HasMaxLength(2000);
            entity.Property(t => t.Estado).IsRequired().HasMaxLength(20);
            entity.ToTable("Tareas", table => table.HasCheckConstraint(
                "CK_Tareas_Estado", "Estado IN ('Pendiente', 'En Progreso', 'Finalizada')"));
            entity.HasOne(t => t.UsuarioAsignado)
                .WithMany(u => u.Tareas)
                .HasForeignKey(t => t.UsuarioAsignadoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
