using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GestionP.Domain.Dtos;
using GestionP.Domain.Entities;
using GestionP.Domain.Interfaces;


namespace GestionP.Infrastructure.Services
{
    public class ProfesorService : IProfesorService
    {
        private readonly IProfesorRepository _repository;
        private readonly IMapper _mapper;

        public ProfesorService(IProfesorRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProfesorDto>> ObtenerTodosLosProfesoresAsync()
        {
            var profesores = await _repository.ObtenerTodoAsync();
            return _mapper.Map<IEnumerable<ProfesorDto>>(profesores);
        }

        public async Task<bool> RegistrarProfesorAsync(ProfesorCreateDto profesorDto)
        {
            //Reglas de negocio para validar el estudiante Nivel 5
            // No permitimos correos que no sean del dominio @itm.edu.co
            if (profesorDto.Nombre == "Error")
            {
                throw new Exception("Error de prueba"); // No se permite registrar el estudiante
            }
            if (string.IsNullOrWhiteSpace(profesorDto.Especialidad))
            {
                throw new Exception("La especialidad no puede estar vacía");
            }
            if (profesorDto.Especialidad == "Arquitectura")
            {
                Console.WriteLine("Perfil Senior Detectado");
            }

            var profesor = _mapper.Map<Profesor>(profesorDto);
            profesor.FechaContratacion = DateTime.UtcNow; // Asignamos la fecha de inscripción actual

            await _repository.AgregarAsync(profesor);
            return true; // Estudiante registrado exitosamente
        }

        public async Task<ProfesorDto?> ObtenerPorIdAsync(int id)
        {
            var profesor = await _repository.ObtenerPorIdAsync(id);
            if (profesor == null)
            {
                return null;
            }

            return _mapper.Map<ProfesorDto>(profesor);
        }
    }
}
