using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace gestion_academica_api.Models
{
    [Table("nivel_academico")]
    public class NivelAcademico
    {
        [Key]
        [Column("nivel_academico_id")]
        public int NivelAcademicoId { get; set; }

        [Required(ErrorMessage = "La descripción es requerisa")]
        [StringLength(200)]
        [Column("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("orden")]
        public int Orden { get; set; }

        // Relación 1 a muchos (NivelAcademico a Cursos)
        [JsonIgnore]
        public ICollection<Curso> Cursos { get; set; } = new List<Curso>();
    }
}