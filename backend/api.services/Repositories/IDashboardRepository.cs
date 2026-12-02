using api.models.Responses;

namespace api.services.Repositories;

public interface IDashboardRepository
{
    Task<DashboardResponse> GetResumen();
}
