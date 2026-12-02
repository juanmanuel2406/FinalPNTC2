using api.models.DTOs;
using api.models.Entities;
using api.models.Responses;
using api.services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace api.tareas.Controllers;

[ApiController]
[Route("api/tareas")]
public class TareasController : ControllerBase
{
    private readonly ITareaRepository _tareaRepo;

    public TareasController(ITareaRepository tareaRepo)
    {
        _tareaRepo = tareaRepo;
    }

    [HttpGet]
    public async Task<ActionResult<List<TareaResponse>>> GetAll() => Ok(await _tareaRepo.GetAll());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TareaResponse>> GetById(int id)
    {
        var tarea = await _tareaRepo.GetById(id);
        if (tarea == null) return NotFound(new { Mensaje = "Tarea no encontrada." });
        return Ok(tarea);
    }

    [HttpGet("estado/{estado}")]
    public async Task<ActionResult<List<TareaResponse>>> GetByEstado(string estado)
    {
        if (!EstadosTarea.EsValido(estado)) return BadRequest(new { Mensaje = "El estado no es válido." });
        return Ok(await _tareaRepo.GetAll(estado));
    }

    [HttpPost]
    public async Task<ActionResult<TareaResponse>> Create(GuardarTareaDTO dto)
    {
        var resultado = await _tareaRepo.Create(dto);
        if (!resultado.Estado) return StatusCode(resultado.Codigo, new { resultado.Mensaje });
        return CreatedAtAction(nameof(GetById), new { id = resultado.Dato!.Id }, resultado.Dato);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TareaResponse>> Update(int id, GuardarTareaDTO dto)
    {
        var resultado = await _tareaRepo.Update(id, dto);
        if (!resultado.Estado) return StatusCode(resultado.Codigo, new { resultado.Mensaje });
        return Ok(resultado.Dato);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _tareaRepo.Delete(id)) return NotFound(new { Mensaje = "Tarea no encontrada." });
        return NoContent();
    }
}
