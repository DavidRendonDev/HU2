using Microsoft.AspNetCore.Mvc;
using Universidad.Application.Services;
using Universidad.Domain.Models;

namespace Universidad.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EstudianteController : ControllerBase
{
    private readonly EstudianteService _service;

    public EstudianteController(EstudianteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllEstudiantes());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var estudiante = await _service.GetEstudianteById(id);
        if (estudiante == null) return NotFound("Estudiante no encontrado");
        return Ok(estudiante);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Estudiante estudiante)
    {
        var nuevo = await _service.AddEstudiante(estudiante);
        return Ok(nuevo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Estudiante estudiante)
    {
        var actualizado = await _service.UpdateEstudiante(id, estudiante);
        if (actualizado == null) return NotFound("Estudiante no encontrado");
        return Ok(actualizado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _service.DeleteEstudiante(id);
        if (eliminado == null) return NotFound("No se pudo eliminar el estudiante");
        return Ok("Estudiante eliminado correctamente");
    }
}