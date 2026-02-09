using System.ComponentModel.DataAnnotations;

namespace GestionDeTareas.Models
{
    //Entidad base con el ID común para todas las entidades
    public class BaseEntity
    {


        [Required]
        [Key]
        public int Id { get; set; } 

    }
}
