using api.models.DTOs;
using api.models.Responses;

namespace api.services.Repositories;

public interface ITareaRepository
{
    Task<List<TareaResponse>> GetAll(string? estado = null);
    Task<TareaResponse?> GetById(int id);
    Task<GeneralResponse<TareaResponse>> Create(GuardarTareaDTO dto);
    Task<GeneralResponse<TareaResponse>> Update(int id, GuardarTareaDTO dto);
    Task<bool> Delete(int id);
}
