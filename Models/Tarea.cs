using System.ComponentModel.DataAnnotations;
namespace GestionDeTareas.Models
{


    public enum EstadoTarea
    {
        Pendiente,
        EnProgreso,
        Completada
    }
    public class Tarea: BaseEntity
    {
       
        [Required, MaxLength(100)]
        //String, Obligatorio, Maximo 100 caracteres
            public string Titulo { get; set; } = string.Empty;
            //String, Opcional
            public string Descripcion { get; set; } = string.Empty;
            [Required]
            public DateTime FechaDeCreacion { get; set; }= DateTime.Now;
            [Required]
            public DateTime FechaVencimiento { get; set; }
            [Required]
            public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;

        //Relacion con Usuario
        [Required]
        public Usuario AsociadoA { get; set; } = new Usuario();






    }
}
