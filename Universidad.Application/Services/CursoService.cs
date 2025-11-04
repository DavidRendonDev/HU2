using Universidad.Domain.Interfaces;
using Universidad.Domain.Models;

namespace Universidad.Application.Services;

public class CursoService
{
    private readonly ICursoRepository _cursoRepository;
    private readonly IHorarioRepository _horarioRepository;
    
    public CursoService(ICursoRepository cursoRepository, IHorarioRepository horarioRepository)
    {
        _cursoRepository = cursoRepository;
        _horarioRepository = horarioRepository;
    }

    public async Task<Curso> AddCurso(Curso curso)
    {
        return await _cursoRepository.AddCurso(curso);
    }

    public async Task<IEnumerable<Curso>> GetAllCurso()
    {
        return await _cursoRepository.GetAllCurso();
    }
    
    public async Task<Curso> GetCursoById(int cursoId)
    {
        return await _cursoRepository.GetCursoById(cursoId);
    }

    public async Task<Curso?> UpdateCurso(int id, Curso curso)
    {
        var existe = await _cursoRepository.GetCursoById(id);
            if (existe ==  null) return null;
            
            existe.Nombre = curso.Nombre;
            existe.Descripcion = curso.Descripcion;
            return await _cursoRepository.UpdateCurso(existe);
    }
    
    // PRIMERA LOGICA DE NEGOCIO SUGERIDA
    public async Task<Curso?> DeleteCurso(int cursoId)
    {
        var existe = await _cursoRepository.GetCursoById(cursoId);
        if (existe == null) return null;
        
        var horarios = await _horarioRepository.GetHorariosByCursoId(cursoId);
        if (horarios.Any())
        {
            return null;
        }
        await _cursoRepository.DeleteCurso(existe);
        return null;
    }
    
}