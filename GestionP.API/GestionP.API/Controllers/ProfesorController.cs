using Microsoft.AspNetCore.Mvc;
using GestionP.Domain.Interfaces;
using GestionP.Domain.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace GestionP.API.Controllers
{
    [Authorize] // El Candado: Nadie entra a este controlador sin un token válido
    [Route("api/[controller]")]
    [ApiController]
    public class ProfesorController : ControllerBase
    {
        // 1. Solo dependemos de la Interfaz del Servicio
        private readonly IProfesorService _service;

        // 2. El constructor ahora es mucho más limpio
        public ProfesorController(IProfesorService service)
        {
            _service = service;
        }

        // GET: api/estudiante
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProfesorDto>>> Get()
        {
            // El servicio ya nos devuelve los DTOs mapeados
            var profesoresDto = await _service.ObtenerTodosLosProfesoresAsync();
            return Ok(profesoresDto);
        }

        // GET: api/estudiante/5
        [HttpGet("{Id:int}")]
        public async Task<ActionResult<ProfesorDto>> Get(int id)
        {
            // Nota: Aquí podrías agregar lógica en el Servicio para manejar el Null
            // o mapearlo aquí si el servicio devuelve la entidad (pero mejor en el servicio)
            var profesorDto = await _service.ObtenerPorIdAsync(id);

            if (profesorDto == null)
            {
                return NotFound(new { message = $"Profesor con ID {id} no encontrado" });
            }

            return Ok(profesorDto);
        }

        // POST: api/estudiante
        [HttpPost]
        public async Task<ActionResult> Post([FromBody] ProfesorCreateDto profesorCreateDto)
        {
            // 3. El servicio valida la lógica (como el correo @itm) y guarda
            var resultado = await _service.RegistrarProfesorAsync(profesorCreateDto);

            return Ok(new { message = "Profesor registrado correctamente" });
        }
    }
}
