using Microsoft.AspNetCore.Mvc;
using Universidad.Application.Services;
using Universidad.Domain.Models;

namespace Universidad.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalificacionesController : ControllerBase
{
    private readonly CalificacionesService _service;

    public CalificacionesController(CalificacionesService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllCalificaciones());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var calificacion = await _service.GetCalificacionById(id);
        if (calificacion == null) return NotFound("Calificaci贸n no encontrada");
        return Ok(calificacion);
    }

    [HttpGet("por-estudiante/{estudianteId}")]
    public async Task<IActionResult> GetByEstudiante(int estudianteId)
    {
        return Ok(await _service.GetCalificacionesPorEstudiante(estudianteId));
    }

    [HttpGet("promedio/{estudianteId}")]
    public async Task<IActionResult> GetPromedio(int estudianteId)
    {
        var promedio = await _service.GetPromedioPorEstudiante(estudianteId);
        return Ok(new { EstudianteId = estudianteId, Promedio = promedio });
    }

    [HttpPost]
    public async Task<IActionResult> Add(Calificacion calificacion)
    {
        var error = await _service.AddCalificacion(calificacion);
        if (error != null) return BadRequest(error);
        return Ok("Calificaci贸n registrada correctamente");
    }

    [HttpPut]
    public async Task<IActionResult> Update(Calificacion calificacion)
    {
        var error = await _service.UpdateCalificacion(calificacion);
        if (error != null) return BadRequest(error);
        return Ok("Calificaci贸n actualizada correctamente");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var error = await _service.DeleteCalificacion(id);
        if (error != null) return BadRequest(error);
        return Ok("Calificaci贸n eliminada correctamente");
    }
}