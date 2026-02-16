using System.ComponentModel.DataAnnotations;

namespace VacunacionCOVID.Models
{
    public class TipoVacuna
    {
        [Key]
        public int TipoVacunaID { get; set; }

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        public int CantidadDosis { get; set; }
        public int IntervaloAplicacionVacuna { get; set; }
        public int DiasEntreDosis { get; set; }
        public int DiasEntre23 { get; set; }
        public int DiasEntre34 { get; set; }
        public int DiasEntre45 { get; set; }
    }
}
