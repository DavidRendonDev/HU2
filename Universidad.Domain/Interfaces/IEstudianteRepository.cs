using Universidad.Domain.Models;

namespace Universidad.Domain.Interfaces;

public interface IEstudianteRepository
{
    Task<IEnumerable<Estudiante>> GetAllEstudiantes();
    Task<Estudiante> AddEstudiante(Estudiante estudiante);

    Task<Estudiante> GetEstudianteById(int id);

    Task<Estudiante> UpdateEstudiante(Estudiante estudiante);
    Task DeleteEstudiante(Estudiante estudiante);
}