using Microsoft.EntityFrameworkCore;
using Universidad.Domain.Interfaces;
using Universidad.Domain.Models;
using Universidad.Infrastructure.Data;

namespace Universidad.Infrastructure.Repositories;

public class EstudianteRepository : IEstudianteRepository
{
    private readonly AppDbContext _context;

    public EstudianteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Estudiante>> GetAllEstudiantes()
    {
        return await _context.Estudiantes.ToListAsync();
    }

    public  async Task<Estudiante> AddEstudiante(Estudiante estudiante)
    {
        _context.Estudiantes.Add(estudiante);
        await _context.SaveChangesAsync();
        return estudiante;
    }

    public  async Task<Estudiante> GetEstudianteById(int id)
    {
        return await _context.Estudiantes.FindAsync(id);
    }

    public async Task<Estudiante> UpdateEstudiante(Estudiante estudiante)
    {
        _context.Estudiantes.Update(estudiante);
        await _context.SaveChangesAsync();
        return estudiante;

    }

    public Task DeleteEstudiante(Estudiante estudiante)
    {
        _context.Estudiantes.Remove(estudiante);
        return _context.SaveChangesAsync();
    }
}