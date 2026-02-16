using System.ComponentModel.DataAnnotations;
using VacunacionCOVID.Models;

public class Persona
{
    public int Id { get; set; }

    [Required]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public string Apellido1 { get; set; } = string.Empty;

    [Required]
    public string Apellido2 { get; set; } = string.Empty;

    [Required]
    public string Sexo { get; set; } = string.Empty;

    [Required]
    public string Identificacion { get; set; } = string.Empty;

    public DateTime FechaVacunacion { get; set; }

    public int TipoVacunaId { get; set; }
    public TipoVacuna? TipoVacuna { get; set; }

    public ICollection<PersonaSintoma> PersonaSintomas { get; set; } = new List<PersonaSintoma>();
}
