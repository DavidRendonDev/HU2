using Universidad.Domain.Interfaces;
using Universidad.Domain.Models;

namespace Universidad.Application.Services;

public class InscripcionesService
{
    private readonly IInscripcionesRepository _repository;
    private readonly IHorarioRepository _horarioRepository;
    private readonly ICalificacionesRepository _calificacionRepository;

    public InscripcionesService(
        IInscripcionesRepository repository,
        IHorarioRepository horarioRepository,
        ICalificacionesRepository calificacionRepository)
    {
        _repository = repository;
        _horarioRepository = horarioRepository;
        _calificacionRepository = calificacionRepository;
    }

    public async Task<string?> AddInscripcion(Inscripciones inscripciones)
    {
        //Validar cupo máximo
        var horario = await _horarioRepository.GetHorarioById(inscripciones.HorarioId);
        var inscripcionesHorario = await _repository.BuscarPorEstudianteAsync(inscripciones.HorarioId);

        if (inscripcionesHorario.Count() >= horario.CapacidadMaxima)
        {
            return "No se puede inscribir, el cupo máximo fue alcanzado.";
        }

        //Validar conflicto de horario
        var inscripcionesEstudiante = await _repository.BuscarPorEstudianteAsync(inscripciones.EstudianteId);
        foreach (var ins in inscripcionesEstudiante)
        {
            var otroHorario = await _horarioRepository.GetHorarioById(ins.HorarioId);
            if (otroHorario.Dia == horario.Dia)
            {
                var horaInicio = TimeSpan.Parse(horario.HoraInicio);
                var horaFin = TimeSpan.Parse(horario.HoraFin);
                var otroInicio = TimeSpan.Parse(otroHorario.HoraInicio);
                var otroFin = TimeSpan.Parse(otroHorario.HoraFin);

                bool seCruza = horaInicio < otroFin && otroInicio < horaFin;
                if (seCruza)
                    return "El estudiante ya tiene una sección con horario superpuesto.";
            }
        }


        // Si pasa las validaciones, se registra
        await _repository.CrearAsync(inscripciones);
        return null;
    }

    public async Task<IEnumerable<Inscripciones>> ListarAsync()
    {
        return await _repository.ListarAsync();
    }

    public async Task<IEnumerable<Inscripciones>> GetInscripcionesByEstudianteId(int estudianteId)
    {
        return await _repository.BuscarPorEstudianteAsync(estudianteId);
    }

    public async Task<IEnumerable<Inscripciones>> GetInscripcionesByCursoId(int cursoId)
    {
        return await _repository.BuscarPorCursoAsync(cursoId);
    }
    
}