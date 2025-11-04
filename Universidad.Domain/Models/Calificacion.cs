using System.ComponentModel.DataAnnotations.Schema;

namespace Universidad.Domain.Models;

public class Calificacion
{
    public int Id { get; set; }
    public double Nota { get; set; }
    
    [ForeignKey("InscripcionId")]
    public int InscripcionId { get; set; }
    public Inscripciones? Inscripcion { get; set; }
    
    [ForeignKey("EstudianteId")]
    public int EstudianteId { get; set; }
    public Estudiante? Estudiante { get; set; }
    
}