namespace api.models.Entities;

public class Tarea
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public string Estado { get; set; } = EstadosTarea.Pendiente;
    public int UsuarioAsignadoId { get; set; }
    public Usuario UsuarioAsignado { get; set; } = null!;
}
