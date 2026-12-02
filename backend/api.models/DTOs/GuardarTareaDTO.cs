using System.ComponentModel.DataAnnotations;

namespace api.models.DTOs;

public class GuardarTareaDTO
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(150, ErrorMessage = "El título admite hasta 150 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "La descripción admite hasta 2000 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [RegularExpression("^(Pendiente|En Progreso|Finalizada)$", ErrorMessage = "El estado no es válido.")]
    public string Estado { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un usuario.")]
    public int UsuarioAsignadoId { get; set; }
}
