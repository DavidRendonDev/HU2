using Microsoft.AspNetCore.Mvc;
using Universidad.Application.Services;
using Universidad.Domain.Models;

namespace Universidad.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfesorController : ControllerBase
{
    private readonly ProfesorService _service;

    public ProfesorController(ProfesorService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllProfesors());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var profesor = await _service.GetProfesorById(id);
        if (profesor == null) return NotFound("Profesor no encontrado");
        return Ok(profesor);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Profesor profesor)
    {
        var nuevo = await _service.AddProfesor(profesor);
        return Ok(nuevo);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Profesor profesor)
    {
        var actualizado = await _service.UpdateProfesor(id, profesor);
        if (actualizado == null) return NotFound("Profesor no encontrado");
        return Ok(actualizado);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _service.DeleteProfesor(id);
        if (eliminado == null) return NotFound("No se pudo eliminar el profesor");
        return Ok("Profesor eliminado correctamente");
    }
}