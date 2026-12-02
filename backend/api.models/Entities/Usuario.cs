namespace api.models.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime FechaAlta { get; set; }
    public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
}
