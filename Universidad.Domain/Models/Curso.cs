using System.ComponentModel.DataAnnotations.Schema;

namespace Universidad.Domain.Models;

public class Curso
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = String.Empty;
    [ForeignKey("ProfesorId")]
    public int ProfesorId { get; set; }
    public Profesor? Profesor { get; set; }

    public List<Horario> Horarios { get; set; } = new();
}