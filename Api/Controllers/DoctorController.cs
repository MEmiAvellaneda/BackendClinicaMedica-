using AccesoDatos.Contratos;
using Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<DoctorController> _logger;

        public DoctorController(
            IUnitOfWork unitOfWork,
            IWebHostEnvironment environment,
            ILogger<DoctorController> logger)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<Doctor>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<Doctor>>> ObtenerTodos()
        {
            using var uow = _unitOfWork.Create(_environment.IsDevelopment());
            var medicos = await uow.Repositorios.DoctorRepositorio.ObtenerTodosAsync();
            return Ok(medicos);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Doctor), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Doctor>> ObtenerPorId(Guid id)
        {
            using var uow = _unitOfWork.Create(_environment.IsDevelopment());
            var medico = await uow.Repositorios.DoctorRepositorio.ObtenerPorIdAsync(id);
            if (medico == null)
                return NotFound(new { mensaje = "Médico no encontrado" });
            return Ok(medico);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Doctor), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Doctor>> Crear([FromBody] CrearDoctorDto dto)
        {
            using var uow = _unitOfWork.Create(_environment.IsDevelopment());
            try
            {
                // Validaciones de negocio aquí si es necesario

                var medico = new Doctor
                {
                    // Asignar propiedades desde el dto
                    // Ejemplo:
                    // Nombre = dto.Nombre,
                    // Apellido = dto.Apellido,
                    // Matricula = dto.Matricula,
                    // etc.
                };

                await uow.Repositorios.DoctorRepositorio.CrearAsync(medico);
                await uow.GuardarCambios();

                return Created("", medico);
            }
            catch (Exception ex)
            {
                await uow.CancelarCambios();
                _logger.LogError(ex, "Error al crear Médico");
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }
    }

    // DTO de ejemplo para crear médico
    public record CrearDoctorDto(
        string Nombre,
        string Apellido,
        string Matricula,
        string? Email
    );
}
