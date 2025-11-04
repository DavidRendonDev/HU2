using Universidad.Domain.Models;

namespace Universidad.Domain.Interfaces;

public interface IHorarioRepository
{
    Task<IEnumerable<Horario>> GetAllHorarios();
    Task<Horario> AddHorario(Horario horario);
    Task<Horario> GetHorarioById(int id);
    Task<Horario> UpdateHorario(Horario horario);
    Task DeleteHorario(Horario horario);
    Task<IEnumerable<Horario>> GetHorariosByCursoId(int cursoId);
}