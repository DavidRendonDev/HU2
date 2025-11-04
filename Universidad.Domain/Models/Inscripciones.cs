using System.ComponentModel.DataAnnotations.Schema;

namespace Universidad.Domain.Models;

public class Inscripciones
{
    public int Id { get; set; }
    
    [ForeignKey("EstudianteId")]
    public int EstudianteId { get; set; }
    public Estudiante? Estudiante { get; set; }
    
    [ForeignKey("HorarioId")]
    public int HorarioId { get; set; }
    public Horario? Horario { get; set; }
    
    public Calificacion? Calificacion { get; set; }
    
    [ForeignKey("CursoId")]
    public int CursoId { get; set; }
    public Curso? Curso { get; set; }
}