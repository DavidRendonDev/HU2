using Universidad.Domain.Models;

namespace Universidad.Domain.Interfaces;

public interface ICursoRepository
{
    Task<IEnumerable<Curso>> GetAllCurso();
    Task<Curso> AddCurso(Curso curso);
    
    Task<Curso> GetCursoById(int id);
    
    Task<Curso> UpdateCurso(Curso curso);
    Task DeleteCurso(Curso curso);
}