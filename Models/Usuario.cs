using System.ComponentModel.DataAnnotations;
namespace GestionDeTareas.Models
{
    public class Usuario:BaseEntity
    {
        [Required]
        public string nombre { get; set; }=string.Empty;

        [Required,EmailAddress]
        //Email, Obligatorio, Formato valido
        public string Email { get; set; }=string.Empty;
        //Todo: Agregar constraint para que el Email sea unico.


    }
}
