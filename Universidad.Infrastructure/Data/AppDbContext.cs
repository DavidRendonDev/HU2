using Microsoft.EntityFrameworkCore;
using Universidad.Domain.Models;

namespace Universidad.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Profesor> Profesores { get; set; }
    public DbSet<Curso> Cursos { get; set; }
    public DbSet<Horario> Horarios { get; set; }
    public DbSet<Estudiante> Estudiantes { get; set; }
    public DbSet<Inscripciones> Inscripciones { get; set; }
    public DbSet<Calificacion> Calificaciones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------- Profesor 1–N Curso ----------
        modelBuilder.Entity<Curso>()
            .HasOne(c => c.Profesor)
            .WithMany(p => p.Cursos)
            .HasForeignKey(c => c.ProfesorId)
            .OnDelete(DeleteBehavior.Restrict);

        // ---------- Curso 1–N Horario ----------
        modelBuilder.Entity<Horario>()
            .HasOne(h => h.Curso)
            .WithMany(c => c.Horarios)
            .HasForeignKey(h => h.CursoId)
            .OnDelete(DeleteBehavior.Cascade);

        // ---------- Estudiante N–N Horario (mediante Inscripciones) ----------
        modelBuilder.Entity<Inscripciones>()
            .HasOne(i => i.Estudiante)
            .WithMany(e => e.Inscripciones)
            .HasForeignKey(i => i.EstudianteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Inscripciones>()
            .HasOne(i => i.Horario)
            .WithMany(h => h.Inscripciones)
            .HasForeignKey(i => i.HorarioId)
            .OnDelete(DeleteBehavior.Cascade);

        // ---------- Inscripción 1–1 Calificación ----------
        modelBuilder.Entity<Calificacion>()
            .HasOne(c => c.Inscripcion)
            .WithOne(i => i.Calificacion)
            .HasForeignKey<Calificacion>(c => c.InscripcionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}



    
