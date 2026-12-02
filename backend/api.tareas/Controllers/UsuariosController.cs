using api.models.DTOs;
using api.models.Responses;
using api.services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace api.tareas.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioRepository _usuarioRepo;

    public UsuariosController(IUsuarioRepository usuarioRepo)
    {
        _usuarioRepo = usuarioRepo;
    }

    [HttpGet]
    public async Task<ActionResult<List<UsuarioResponse>>> GetAll() => Ok(await _usuarioRepo.GetAll());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioResponse>> GetById(int id)
    {
        var usuario = await _usuarioRepo.GetById(id);
        if (usuario == null) return NotFound(new { Mensaje = "Usuario no encontrado." });
        return Ok(usuario);
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioResponse>> Create(CrearUsuarioDTO dto)
    {
        var resultado = await _usuarioRepo.Create(dto);
        if (!resultado.Estado) return StatusCode(resultado.Codigo, new { resultado.Mensaje });
        return CreatedAtAction(nameof(GetById), new { id = resultado.Dato!.Id }, resultado.Dato);
    }
}
