using GestionDeTareas.Models;
using GestionDeTareas.Services.Interfaces;

namespace GestionDeTareas.Services
{
    public class TareaService : ITareaService
    {
        Task<Tarea> ITareaService.createTarea(Tarea nuevaTarea)
        {
            throw new NotImplementedException();
        }

        Task<Tarea> ITareaService.DeleteTareaById(int id)
        {
            throw new NotImplementedException();
        }

        Task<List<Tarea>> ITareaService.getAllTareas()
        {
            throw new NotImplementedException();
        }

        Task<Tarea> ITareaService.getTareaById(int id)
        {
            throw new NotImplementedException();
        }

        Task<Tarea> ITareaService.updateTarea(int id, Tarea tareaActualizada)
        {
            throw new NotImplementedException();
        }
    }
}
