using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Universidad.Domain.Interfaces;
using Universidad.Domain.Models;
using Universidad.Infrastructure.Data;

namespace Universidad.Infrastructure.Repositories;

public class CalificacionesRepository : ICalificacionesRepository
{
    private readonly AppDbContext _context;
    
    public CalificacionesRepository(AppDbContext context)
    {
        _context = context;
    }
    
    public  async Task<IEnumerable<Calificacion>> GetAll()
    {
        return await _context.Calificaciones.ToListAsync();
    }

    public async Task<Calificacion> GetById(int id)
    {
        return await _context.Calificaciones.FindAsync(id);
    }

    public async Task<List<Calificacion>> GetByCalificacion(int EstudianteId)
    {
        return await _context.Calificaciones
            .Where(c => c.EstudianteId == EstudianteId)
            .ToListAsync();
    }


    public  async Task<Calificacion> Add(Calificacion calificacion)
    {
       await _context.Calificaciones.AddAsync(calificacion);
       return calificacion;
    }

    public async Task<Calificacion> Update(Calificacion calificacion)
    {
        _context.Calificaciones.Update(calificacion);
        return calificacion;
    }

    public async Task<bool> Delete(int id)
    {
        var calificacion = await _context.Calificaciones.FindAsync(id);
        if (calificacion == null)
            return false;
        _context.Calificaciones.Remove(calificacion);
        return true;
    }

    public  async Task<List<Estudiante?>> GetPromedioEstudiante(int EstudianteId)
    {
        return await _context.Calificaciones
            .Where(c => c.EstudianteId == EstudianteId)
            .Select(c => c.Estudiante)
            .ToListAsync();
    }
}