using Microsoft.AspNetCore.Mvc;
using Universidad.Application.Services;
using Universidad.Domain.Models;

namespace Universidad.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CursoController : ControllerBase
{
    private readonly CursoService _service;

    public CursoController(CursoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cursos = await _service.GetAllCurso();
        return Ok(cursos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var curso = await _service.GetCursoById(id);
        if (curso == null) return NotFound("Curso no encontrado");
        return Ok(curso);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Curso curso)
    {
        var creado = await _service.AddCurso(curso);
        return Ok(creado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Curso curso)
    {
        var actualizado = await _service.UpdateCurso(id, curso);
        if (actualizado == null) return NotFound("Curso no encontrado");
        return Ok(actualizado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _service.DeleteCurso(id);
        if (eliminado == null) return NotFound("No se puede eliminar el curso");
        return Ok("Curso eliminado correctamente");
    }
}