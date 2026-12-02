using System.ComponentModel.DataAnnotations;

namespace api.models.DTOs;

public class CrearUsuarioDTO
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre admite hasta 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresá un email válido.")]
    [StringLength(254)]
    public string Email { get; set; } = string.Empty;
}
