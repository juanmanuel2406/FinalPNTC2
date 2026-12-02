using api.models.Entities;
using api.models.Responses;
using api.services.Data;
using api.services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace api.services.v1;

public class DashboardService : IDashboardRepository
{
    private readonly AppDbContext _db;

    public DashboardService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardResponse> GetResumen()
    {
        // Una transacción mantiene coherencia si alguien modifica tareas durante la consulta.
        await using var transaction = await _db.Database.BeginTransactionAsync();
        var cantidades = await _db.Tareas.AsNoTracking()
            .GroupBy(t => t.Estado)
            .Select(g => new { Estado = g.Key, Cantidad = g.Count() }).ToListAsync();

        var usuario = await _db.Usuarios.AsNoTracking()
            .Where(u => u.Tareas.Any())
            .Select(u => new UsuarioDestacadoResponse
            {
                Id = u.Id, Nombre = u.Nombre, CantidadTareas = u.Tareas.Count
            })
            .OrderByDescending(u => u.CantidadTareas).ThenBy(u => u.Id).FirstOrDefaultAsync();
        await transaction.CommitAsync();

        return new DashboardResponse
        {
            TotalTareas = cantidades.Sum(c => c.Cantidad),
            Pendientes = cantidades.FirstOrDefault(c => c.Estado == EstadosTarea.Pendiente)?.Cantidad ?? 0,
            EnProgreso = cantidades.FirstOrDefault(c => c.Estado == EstadosTarea.EnProgreso)?.Cantidad ?? 0,
            Finalizadas = cantidades.FirstOrDefault(c => c.Estado == EstadosTarea.Finalizada)?.Cantidad ?? 0,
            UsuarioConMasTareas = usuario
        };
    }
}
