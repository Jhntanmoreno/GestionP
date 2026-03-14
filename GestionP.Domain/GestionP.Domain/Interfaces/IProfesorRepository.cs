using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GestionP.Domain.Entities;

namespace GestionP.Domain.Interfaces
{
    public interface IProfesorRepository
    {
        Task<IEnumerable<Profesor>> ObtenerTodoAsync();
        Task<Profesor?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Profesor profesor);
    }
}
