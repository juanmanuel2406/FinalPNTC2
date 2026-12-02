using api.models.DTOs;
using api.models.Entities;
using api.models.Responses;
using api.services.Data;
using api.services.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace api.services.v1;

public class UsuarioService : IUsuarioRepository
{
    private readonly AppDbContext _db;

    public UsuarioService(AppDbContext db)
    {
        _db = db;
    }

    private IQueryable<UsuarioResponse> Consulta()
    {
        return _db.Usuarios.AsNoTracking().Select(u => new UsuarioResponse
        {
            Id = u.Id, Nombre = u.Nombre, Email = u.Email, FechaAlta = u.FechaAlta
        });
    }

    public Task<List<UsuarioResponse>> GetAll() => Consulta().OrderBy(u => u.Nombre).ThenBy(u => u.Id).ToListAsync();

    public Task<UsuarioResponse?> GetById(int id) => Consulta().FirstOrDefaultAsync(u => u.Id == id);

    public async Task<GeneralResponse<UsuarioResponse>> Create(CrearUsuarioDTO dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _db.Usuarios.AnyAsync(u => u.Email == email))
            return new() { Codigo = 409, Mensaje = "Ya existe un usuario con ese email." };

        var usuario = new Usuario
        {
            Nombre = dto.Nombre.Trim(), Email = email, FechaAlta = DateTime.UtcNow
        };
        _db.Usuarios.Add(usuario);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            return new() { Codigo = 409, Mensaje = "Ya existe un usuario con ese email." };
        }
        return new() { Estado = true, Codigo = 201, Dato = await GetById(usuario.Id) };
    }
}
