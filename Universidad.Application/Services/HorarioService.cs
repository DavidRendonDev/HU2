using Universidad.Domain.Interfaces;
using Universidad.Domain.Models;

namespace Universidad.Application.Services;

public class HorarioService
{
    private readonly IHorarioRepository _repository;
    
    public HorarioService(IHorarioRepository repository)
    {
        _repository = repository;
    }

    public async Task<Horario> AddHorario(Horario horario)
    {
        return await _repository.AddHorario(horario);
    }
    
    public async Task<IEnumerable<Horario>> GetAllHorarios()
    {
        return await _repository.GetAllHorarios();
    }

    public async Task<Horario> GetHorarioById(int id)
    {
        return await _repository.GetHorarioById(id);
    }

    public async Task<Horario> UpdateHorario(int id, Horario horario)
    {
        var existe = await _repository.GetHorarioById(id);
        if(existe == null) return null;

        existe.Dia = horario.Dia;
        existe.HoraInicio = horario.HoraInicio;
        existe.HoraFin = horario.HoraFin;
        existe.Aula = horario.Aula;
        existe.CapacidadMaxima = horario.CapacidadMaxima;
        
        return await _repository.UpdateHorario(existe);
    }

    public async Task<Horario?> DeleteHorario(int id)
    {

        var existe = await _repository.GetHorarioById(id);
        if (existe == null) return null;
            
            await _repository.DeleteHorario(existe);
            return existe;
        
    }
}