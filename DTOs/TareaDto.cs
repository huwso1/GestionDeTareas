using System.ComponentModel.DataAnnotations;

namespace GestionDeTareas.DTOs
{
    public class TareaDto
    {
        [Required]
        public int Id { get; set; }
    }
}
