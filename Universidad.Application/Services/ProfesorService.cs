using Universidad.Domain.Interfaces;
using Universidad.Domain.Models;

namespace Universidad.Application.Services;

public class ProfesorService
{
    private readonly IProfesorRepository _repository;

    public ProfesorService(IProfesorRepository repository)
    {
        _repository = repository;
    }

    public async Task<Profesor> AddProfesor(Profesor profesor)
    {
        return await _repository.AddProfesor(profesor);
    }

    public async Task<IEnumerable<Profesor>> GetAllProfesors()
    {
        return await _repository.GetAllProfesores();
    }

    public async Task<Profesor> GetProfesorById(int id)
    {
        return await _repository.GetProfesorById(id);
    }

    public async Task<Profesor> UpdateProfesor(int id, Profesor profesor)
    {
        var existe = await _repository.GetProfesorById(id);
        if (existe == null) return null;
        
        existe.Nombre = profesor.Nombre;
        existe.Especialidad = profesor.Especialidad;
        
        return await _repository.UpdateProfesor(existe);
        

    }

    public async Task<Profesor> DeleteProfesor(int id)
    {
        var existe = await _repository.GetProfesorById(id);
        if (existe == null) return null;
        
        await _repository.DeleteProfesor(existe);
        return existe;
    }
    
}