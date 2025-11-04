using Microsoft.EntityFrameworkCore;
using Universidad.Domain.Interfaces;
using Universidad.Domain.Models;
using Universidad.Infrastructure.Data;

namespace Universidad.Infrastructure.Repositories;

public class ProfesorRepository : IProfesorRepository
{
    private readonly AppDbContext _context;

    public ProfesorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Profesor>> GetAllProfesores()
    {
        return await _context.Profesores.ToListAsync();
    }

    public async Task<Profesor> AddProfesor(Profesor profesor)
    {
        _context.Profesores.Add(profesor);
        await _context.SaveChangesAsync();
        return profesor;
    }

    public async Task<Profesor> GetProfesorById(int id)
    {
        return await _context.Profesores.FindAsync(id);
    }

    public async Task<Profesor> UpdateProfesor(Profesor profesor)
    {
        _context.Profesores.Update(profesor);
        await _context.SaveChangesAsync();
        return profesor;
    }

    public async Task DeleteProfesor(Profesor profesor)
    {
       _context.Profesores.Remove(profesor);
       await _context.SaveChangesAsync();
    }
}