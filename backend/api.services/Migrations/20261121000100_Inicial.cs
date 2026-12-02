using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace api.services.Migrations;

public partial class Inicial : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Usuarios",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                Nombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 254, nullable: false),
                FechaAlta = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Usuarios", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Tareas",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
                Titulo = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                Descripcion = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                FechaCreacion = table.Column<DateTime>(type: "TEXT", nullable: false),
                Estado = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                UsuarioAsignadoId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tareas", x => x.Id);
                table.CheckConstraint("CK_Tareas_Estado", "Estado IN ('Pendiente', 'En Progreso', 'Finalizada')");
                table.ForeignKey("FK_Tareas_Usuarios_UsuarioAsignadoId", x => x.UsuarioAsignadoId,
                    "Usuarios", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex("IX_Usuarios_Email", "Usuarios", "Email", unique: true);
        migrationBuilder.CreateIndex("IX_Tareas_UsuarioAsignadoId", "Tareas", "UsuarioAsignadoId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Tareas");
        migrationBuilder.DropTable("Usuarios");
    }
}
