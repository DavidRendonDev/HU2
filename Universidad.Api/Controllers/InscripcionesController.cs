using Microsoft.AspNetCore.Mvc;
using Universidad.Application.Services;
using Universidad.Domain.Models;

namespace Universidad.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InscripcionesController : ControllerBase
{
    private readonly InscripcionesService _service;

    public InscripcionesController(InscripcionesService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.ListarAsync());
    }

    [HttpGet("por-estudiante/{estudianteId}")]
    public async Task<IActionResult> GetByEstudiante(int estudianteId)
    {
        return Ok(await _service.GetInscripcionesByEstudianteId(estudianteId));
    }

    [HttpGet("por-curso/{cursoId}")]
    public async Task<IActionResult> GetByCurso(int cursoId)
    {
        return Ok(await _service.GetInscripcionesByCursoId(cursoId));
    }

    [HttpPost]
    public async Task<IActionResult> Add(Inscripciones inscripcion)
    {
        var error = await _service.AddInscripcion(inscripcion);
        if (error != null) return BadRequest(error);
        return Ok("Inscripción registrada correctamente");
    }
}