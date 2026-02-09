using System.ComponentModel.DataAnnotations;
namespace GestionDeTareas.DTOs
{
    public record Usuario
    {
       
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
    }
}
