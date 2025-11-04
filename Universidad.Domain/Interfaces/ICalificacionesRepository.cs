using Universidad.Domain.Models;

namespace Universidad.Domain.Interfaces;

public interface ICalificacionesRepository
{
    Task<IEnumerable<Calificacion>> GetAll();
    
    Task<Calificacion> GetById(int id);   
    
    Task<List<Calificacion>> GetByCalificacion(int EstudianteId);
    
    Task<Calificacion> Add(Calificacion calificacion);
    
    Task<Calificacion> Update(Calificacion calificacion);
    
    Task<bool> Delete(int id);
    
    Task<List<Estudiante?>> GetPromedioEstudiante(int EstudianteId);
}