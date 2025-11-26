using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gestion_academica_api.Models
{
    [Table("curso")]
    public class Curso
    {
        [Key]
        [Column("curso_id")]
        public int CursoId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("codigo_curso")]
        public string CodigoCurso { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("nombre_curso")]
        public string NombreCurso { get; set; } = string.Empty;

        [Column("creditos")]
        public int Creditos { get; set; }

        [Column("horas_semanales")]
        public int HorasSemanales { get; set; }

        // Clave foránea
        [Column("nivel_academico_id")]
        public int NivelAcademicoId { get; set; }

        // Relación: Curso pertenece a un NivelAcademico
        public NivelAcademico? NivelAcademico { get; set; }
    }
}