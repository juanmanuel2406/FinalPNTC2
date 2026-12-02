using api.models.DTOs;
using api.models.Responses;

namespace api.services.Repositories;

public interface IUsuarioRepository
{
    Task<List<UsuarioResponse>> GetAll();
    Task<UsuarioResponse?> GetById(int id);
    Task<GeneralResponse<UsuarioResponse>> Create(CrearUsuarioDTO dto);
}
