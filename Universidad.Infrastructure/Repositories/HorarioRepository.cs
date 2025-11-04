using Microsoft.EntityFrameworkCore;
using Universidad.Domain.Interfaces;
using Universidad.Domain.Models;
using Universidad.Infrastructure.Data;

namespace Universidad.Infrastructure.Repositories;

public class HorarioRepository : IHorarioRepository
{
    private readonly AppDbContext _context;

    public HorarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Horario>> GetAllHorarios()
    {
        return await _context.Horarios.Include(h => h.Curso).ToListAsync();
    }

    public async Task<Horario> AddHorario(Horario horario)
    {
        _context.Horarios.Add(horario); await _context.SaveChangesAsync();
        return horario;
    }

    public async Task<Horario> GetHorarioById(int id)
    {
        return await _context.Horarios.Include(h => h.Curso).FirstOrDefaultAsync(h => h.Id == id);
    }

    public async Task<Horario> UpdateHorario(Horario horario)
    {
        _context.Horarios.Update(horario);
        await _context.SaveChangesAsync();
        return horario;
    }

    public async Task DeleteHorario(Horario horario)
    {
        _context.Horarios.Remove(horario);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Horario>> GetHorariosByCursoId(int cursoId)
    {
        return await _context.Horarios.Where(h => h.CursoId == cursoId).ToListAsync(); 
    }
}