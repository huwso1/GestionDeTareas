using GestionDeTareas.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionDeTareas.Context
{
    public class GestionDeTareasContext: DbContext
    {

        public GestionDeTareasContext(DbContextOptions<GestionDeTareasContext> options) : base(options)
        {

        }

        



        public DbSet<Tarea> Tareas { get; set; } = null!;
        public DbSet<Usuario> Usuarios { get; set; } = null!;

    }
}
