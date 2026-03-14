using System.ComponentModel.DataAnnotations;

namespace GestionP.Domain.Entities
{
    public class Profesor
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public string Especialidad { get; set; } = string.Empty;

        [EmailAddress]
        [Required]
        public string Email { get; set; } = string.Empty;

        public DateTime FechaContratacion { get; set; } = DateTime.Now;
    }
}
