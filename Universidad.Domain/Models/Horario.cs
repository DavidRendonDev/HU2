using System.ComponentModel.DataAnnotations.Schema;

namespace Universidad.Domain.Models;

public class Horario
{
    public int Id { get; set; }
    public string Dia { get; set; } = string.Empty;
    public string HoraInicio { get; set; } =  string.Empty;
    public string HoraFin { get; set; } =  string.Empty;
    public string Aula { get; set; } =  string.Empty;
    public int CapacidadMaxima { get; set; } =  0;
    
    [ForeignKey("CursoId")]
    public int? CursoId { get; set; }
    public Curso? Curso { get; set; }

    public List<Inscripciones> Inscripciones { get; set; } = new();
}