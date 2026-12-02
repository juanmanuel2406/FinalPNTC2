using api.models.DTOs;
using api.models.Entities;
using api.models.Responses;
using api.services.Data;
using api.services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace api.services.v1;

public class TareaService : ITareaRepository
{
    private readonly AppDbContext _db;

    public TareaService(AppDbContext db)
    {
        _db = db;
    }

    private IQueryable<TareaResponse> Consulta()
    {
        return _db.Tareas.AsNoTracking().Select(t => new TareaResponse
        {
            Id = t.Id, Titulo = t.Titulo, Descripcion = t.Descripcion,
            FechaCreacion = t.FechaCreacion, Estado = t.Estado,
            UsuarioAsignadoId = t.UsuarioAsignadoId, UsuarioAsignadoNombre = t.UsuarioAsignado.Nombre
        });
    }

    public Task<List<TareaResponse>> GetAll(string? estado = null)
    {
        var consulta = Consulta();
        if (estado != null) consulta = consulta.Where(t => t.Estado == estado);
        return consulta.OrderByDescending(t => t.Id).ToListAsync();
    }

    public Task<TareaResponse?> GetById(int id) => Consulta().FirstOrDefaultAsync(t => t.Id == id);

    public async Task<GeneralResponse<TareaResponse>> Create(GuardarTareaDTO dto)
    {
        if (!await _db.Usuarios.AnyAsync(u => u.Id == dto.UsuarioAsignadoId))
            return new() { Codigo = 400, Mensaje = "El usuario asignado no existe." };

        var tarea = new Tarea { FechaCreacion = DateTime.UtcNow };
        AplicarDatos(tarea, dto);
        _db.Tareas.Add(tarea);
        await _db.SaveChangesAsync();
        return new() { Estado = true, Codigo = 201, Dato = await GetById(tarea.Id) };
    }

    public async Task<GeneralResponse<TareaResponse>> Update(int id, GuardarTareaDTO dto)
    {
        var tarea = await _db.Tareas.FindAsync(id);
        if (tarea == null) return new() { Codigo = 404, Mensaje = "Tarea no encontrada." };
        if (!await _db.Usuarios.AnyAsync(u => u.Id == dto.UsuarioAsignadoId))
            return new() { Codigo = 400, Mensaje = "El usuario asignado no existe." };

        AplicarDatos(tarea, dto);
        await _db.SaveChangesAsync();
        return new() { Estado = true, Codigo = 200, Dato = await GetById(id) };
    }

    public async Task<bool> Delete(int id)
    {
        var tarea = await _db.Tareas.FindAsync(id);
        if (tarea == null) return false;
        _db.Tareas.Remove(tarea);
        await _db.SaveChangesAsync();
        return true;
    }

    private static void AplicarDatos(Tarea tarea, GuardarTareaDTO dto)
    {
        tarea.Titulo = dto.Titulo.Trim();
        tarea.Descripcion = dto.Descripcion?.Trim() ?? string.Empty;
        tarea.Estado = dto.Estado;
        tarea.UsuarioAsignadoId = dto.UsuarioAsignadoId;
    }
}
