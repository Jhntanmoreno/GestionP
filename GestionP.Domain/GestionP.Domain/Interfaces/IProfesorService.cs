using GestionP.Domain.Dtos;


namespace GestionP.Domain.Interfaces
{
    public interface IProfesorService
    {
        Task<IEnumerable<ProfesorDto>> ObtenerTodosLosProfesoresAsync();
        Task<bool> RegistrarProfesorAsync(ProfesorCreateDto profesorDto);
        Task<ProfesorDto?> ObtenerPorIdAsync(int id);
    }
}
