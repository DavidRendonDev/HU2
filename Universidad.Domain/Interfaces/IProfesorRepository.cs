using Universidad.Domain.Models;

namespace Universidad.Domain.Interfaces;

public interface IProfesorRepository
{
    Task<IEnumerable<Profesor>> GetAllProfesores();
    
    Task<Profesor> AddProfesor(Profesor profesor);

    Task<Profesor> GetProfesorById(int id);

    Task<Profesor> UpdateProfesor(Profesor profesor);
    
    Task DeleteProfesor(Profesor profesor);
}