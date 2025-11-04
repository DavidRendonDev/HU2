using Universidad.Domain.Interfaces;
using Universidad.Domain.Models;

namespace Universidad.Application.Services;

public class CalificacionesService
{
    private readonly ICalificacionesRepository _repository;
    private readonly IInscripcionesRepository _inscripcionesRepository;

    public CalificacionesService(
        ICalificacionesRepository repository,
        IInscripcionesRepository inscripcionesRepository)
    {
        _repository = repository;
        _inscripcionesRepository = inscripcionesRepository;
    }

    //  Crear calificación
    public async Task<string?> AddCalificacion(Calificacion calificacion)
    {
        // Validar que la inscripción exista
        var inscripcion = await _inscripcionesRepository.BuscarPorIdAsync(calificacion.InscripcionId);
        if (inscripcion == null)
            return "No se puede registrar la calificación, la inscripción no existe.";

        // Validar rango de nota
        if (calificacion.Nota < 0 || calificacion.Nota > 5)
            return "La nota debe estar entre 0 y 5.";

        // Registrar la calificación
        await _repository.Add(calificacion);
        return null;
    }

    //  Obtener todas las calificaciones
    public async Task<IEnumerable<Calificacion>> GetAllCalificaciones()
    {
        return await _repository.GetAll();
    }

    // Obtener calificación por ID
    public async Task<Calificacion?> GetCalificacionById(int id)
    {
        return await _repository.GetById(id);
    }

    // Obtener calificaciones por estudiante
    public async Task<IEnumerable<Calificacion>> GetCalificacionesPorEstudiante(int estudianteId)
    {
        return await _repository.GetByCalificacion(estudianteId);
    }

    //  Actualizar calificación
    public async Task<string?> UpdateCalificacion(Calificacion calificacion)
    {
        var existe = await _repository.GetById(calificacion.Id);
        if (existe == null)
            return "La calificación no existe.";

        if (calificacion.Nota < 0 || calificacion.Nota > 5)
            return "La nota debe estar entre 0 y 5.";

        existe.Nota = calificacion.Nota;
        await _repository.Update(existe);
        return null;
    }

    // Eliminar calificación
    public async Task<string?> DeleteCalificacion(int id)
    {
        var eliminado = await _repository.Delete(id);
        if (!eliminado)
            return "No se encontró la calificación para eliminar.";

        return null;
    }

    //  Obtener promedio de calificaciones por estudiante
    public async Task<double> GetPromedioPorEstudiante(int estudianteId)
    {
        var calificaciones = await _repository.GetByCalificacion(estudianteId);

        if (calificaciones == null || !calificaciones.Any())
            return 0;

        return calificaciones.Average(c => c.Nota);
    }
}