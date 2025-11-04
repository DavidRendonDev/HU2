using Microsoft.AspNetCore.Mvc;
using Universidad.Application.Services;
using Universidad.Domain.Models;

namespace Universidad.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HorarioController : ControllerBase
{
    private readonly HorarioService _service;

    public HorarioController(HorarioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllHorarios());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var horario = await _service.GetHorarioById(id);
        if (horario == null) return NotFound("Horario no encontrado");
        return Ok(horario);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Horario horario)
    {
        var nuevo = await _service.AddHorario(horario);
        return Ok(nuevo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Horario horario)
    {
        var actualizado = await _service.UpdateHorario(id, horario);
        if (actualizado == null) return NotFound("Horario no encontrado");
        return Ok(actualizado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _service.DeleteHorario(id);
        if (eliminado == null) return NotFound("No se pudo eliminar el horario");
        return Ok("Horario eliminado correctamente");
    }
}