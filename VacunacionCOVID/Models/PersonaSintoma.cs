using VacunacionCOVID.Models;

public class PersonaSintoma
{
    public int PersonaId { get; set; }
    public Persona? Persona { get; set; }

    public int SintomaId { get; set; }
    public Sintoma? Sintoma { get; set; }
}