using api.services.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace api.services.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261121000100_Inicial")]
partial class Inicial
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {

        modelBuilder.HasAnnotation("ProductVersion", "8.0.11");
        modelBuilder.Entity("api.models.Entities.Usuario", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Nombre").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            b.Property<string>("Email").IsRequired().HasMaxLength(254).HasColumnType("TEXT");
            b.Property<DateTime>("FechaAlta").HasColumnType("TEXT");
            b.HasKey("Id");
            b.HasIndex("Email").IsUnique();
            b.ToTable("Usuarios");
        });
        modelBuilder.Entity("api.models.Entities.Tarea", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("Titulo").IsRequired().HasMaxLength(150).HasColumnType("TEXT");
            b.Property<string>("Descripcion").IsRequired().HasMaxLength(2000).HasColumnType("TEXT");
            b.Property<DateTime>("FechaCreacion").HasColumnType("TEXT");
            b.Property<string>("Estado").IsRequired().HasMaxLength(20).HasColumnType("TEXT");
            b.Property<int>("UsuarioAsignadoId").HasColumnType("INTEGER");
            b.HasKey("Id");
            b.HasIndex("UsuarioAsignadoId");
            b.ToTable("Tareas", t => t.HasCheckConstraint("CK_Tareas_Estado", "Estado IN ('Pendiente', 'En Progreso', 'Finalizada')"));
        });
        modelBuilder.Entity("api.models.Entities.Tarea", b =>
        {
            b.HasOne("api.models.Entities.Usuario", "UsuarioAsignado").WithMany("Tareas")
                .HasForeignKey("UsuarioAsignadoId").OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("UsuarioAsignado");
        });
        modelBuilder.Entity("api.models.Entities.Usuario", b => b.Navigation("Tareas"));
    }
}
