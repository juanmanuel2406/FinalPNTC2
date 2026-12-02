namespace api.models.Responses;

public class TareaResponse
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int UsuarioAsignadoId { get; set; }
    public string UsuarioAsignadoNombre { get; set; } = string.Empty;
}
