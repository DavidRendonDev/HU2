using Universidad.Domain.Interfaces;
using Universidad.Domain.Models;

namespace Universidad.Application.Services;

public class EstudianteService
{
    private readonly IEstudianteRepository _repository;
    
    public EstudianteService(IEstudianteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Estudiante>> GetAllEstudiantes()
    {
        return await _repository.GetAllEstudiantes();
    }

    public async Task<Estudiante> AddEstudiante(Estudiante estudiante)
    {
        return await _repository.AddEstudiante(estudiante);
    }

    public async Task<Estudiante> GetEstudianteById(int id)
    {
        return await _repository.GetEstudianteById(id);
    }

    public async Task<Estudiante> UpdateEstudiante(int id, Estudiante estudiante)
    {
        var existe = await _repository.GetEstudianteById(id);
        if (existe == null) return null;
        existe.Nombre = estudiante.Nombre;
        existe.Email = estudiante.Email;
        
        return await _repository.UpdateEstudiante(estudiante);
    }

    public async Task<Estudiante> DeleteEstudiante(int id)
    {
        var existe = await _repository.GetEstudianteById(id);
        if (existe == null) return null;
        
        await _repository.DeleteEstudiante(existe);
        return existe;
    }
}