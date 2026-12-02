using api.models.Responses;
using api.services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace api.tareas.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardRepository _dashboardRepo;

    public DashboardController(IDashboardRepository dashboardRepo)
    {
        _dashboardRepo = dashboardRepo;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> GetResumen() => Ok(await _dashboardRepo.GetResumen());
}
