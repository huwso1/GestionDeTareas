using GestionDeTareas.Models;

namespace GestionDeTareas.Services.Interfaces
{
    public interface ITareaService
    {

        public Task<Tarea> getTareaById(int id);

        public Task<List<Tarea>> getAllTareas();

        public Task<Tarea> createTarea(Tarea nuevaTarea);

        public Task<Tarea> updateTarea(int id, Tarea tareaActualizada);

        public Task<Tarea> DeleteTareaById(int id);


    }
}
