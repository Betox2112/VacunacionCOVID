using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VacunacionCOVID.Models
{
    [Table("Sintomas")]
    public class Sintoma
    {
        [Key]
        [Column("SintomaID")]
        public int Id { get; set; }

        [Required]
        [Column("Descripcion")]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<PersonaSintoma> PersonaSintomas { get; set; }
            = new List<PersonaSintoma>();
    }
}