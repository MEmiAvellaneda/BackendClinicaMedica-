using System;
using AccesoDatos.Contratos;
using Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualBasic;

//namespace Api.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]

//    public class IngresosController : ControllerBase
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IWebHostEnvironment _environment;
//        private readonly ILogger<IngresosController> _logger;

//        public IngresosController(IUnitOfWork unitOfWork)
//        {
//            _unitOfWork = unitOfWork;
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetAll()
//        {
//            using var uow = _unitOfWork.Create(false);
//            var ingresos = await uow.Repositorios.IngresoRepositorio.ObtenerTodosAsync();
//            return Ok(ingresos);
//        }
//        /// <summary>
//        /// Obtiene un paciente por su CUIL
//        /// </summary>
//        [HttpGet("ColaEspera")] // <-- Añadir una ruta específica para evitar conflictos
//        [ProducesResponseType(typeof(List<Ingreso>), StatusCodes.Status200OK)]
//        [ProducesResponseType(StatusCodes.Status404NotFound)]
//        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
//        public async Task<ActionResult<List<Ingreso>>> ObtenerColaEspera()
//        {
//            using var uow = _unitOfWork.Create(_environment.IsDevelopment());

//            try
//            {
//                var ingresos = await uow.Repositorios.IngresoRepositorio.ObtenerColaEsperaAsync();

//                return Ok(ingresos);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error al obtener paciente por CUIL");
//                return StatusCode(500, new { mensaje = "Error interno del servidor" });
//            }
//        }

//            [HttpPost]
//        public async Task<IActionResult> Crear([FromBody] CrearIngresoDto dto)
//        {
//            using var uow = _unitOfWork.Create(false);
//            try
//            {
//                var ingreso = new Ingreso
//                {
//                    IngresoId = Guid.NewGuid(),
//                    PacienteId = dto.PacienteId,
//                    EnfermeraId = dto.EnfermeraId,
//                    FechaIngreso = dto.FechaIngreso,
//                    Informe = dto.Informe,
//                    NivelEmergenciaId = dto.NivelEmergenciaId,
//                    Estado = dto.Estado,
//                    TemperaturaC = dto.TemperaturaC,
//                    FrecuenciaCardiacaLpm = dto.FrecuenciaCardiacaLpm,
//                    FrecuenciaRespRpm = dto.FrecuenciaRespRpm,
//                    TensionSistolicaMmHg = dto.TensionSistolicaMmHg,
//                    TensionDiastolicaMmHg = dto.TensionDiastolicaMmHg
//                };

//                await uow.Repositorios.IngresoRepositorio.CrearAsync(ingreso);
//                await uow.GuardarCambios();

//                return CreatedAtAction(nameof(GetAll), new { id = ingreso.IngresoId }, ingreso);
//            }
//            catch (Exception ex)
//            {
//                await uow.CancelarCambios();
//                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
//            }
//        }
//    }

//    // DTO para crear un ingreso
//    public record CrearIngresoDto(
//        Guid PacienteId,
//        Guid EnfermeraId,
//        DateTime FechaIngreso,
//        string Informe,
//        int NivelEmergenciaId,
//        string Estado,
//        decimal? TemperaturaC,
//        decimal FrecuenciaCardiacaLpm,
//        decimal FrecuenciaRespRpm,
//        decimal TensionSistolicaMmHg,
//        decimal TensionDiastolicaMmHg
//    );
//}


// ... usings corregidos ...
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting; // IWebHostEnvironment
// ...

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngresosController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<IngresosController> _logger; // Tipo corregido

        // CONSTRUCTOR CORREGIDO CON TODAS LAS DEPENDENCIAS
        public IngresosController(
            IUnitOfWork unitOfWork,
            IWebHostEnvironment environment,
            ILogger<IngresosController> logger)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
            _logger = logger;
        }

        [HttpGet] // Ruta base: /api/Ingresos
        public async Task<IActionResult> GetAll()
        {
            // ... (método GetAll) ...
            using var uow = _unitOfWork.Create(false);
            var ingresos = await uow.Repositorios.IngresoRepositorio.ObtenerTodosAsync();
            return Ok(ingresos);
        }

        /// <summary>
        /// Obtiene la lista de pacientes en cola de espera.
        /// </summary>
        [HttpGet("ColaEspera")] // RUTA ESPECÍFICA: /api/Ingresos/ColaEspera
        [ProducesResponseType(typeof(List<Ingreso>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<Ingreso>>> ObtenerColaEspera()
        {
            using var uow = _unitOfWork.Create(_environment.IsDevelopment());

            try
            {
                var ingresos = await uow.Repositorios.IngresoRepositorio.ObtenerColaEsperaAsync();

                // Si la lista está vacía, devuelve 404 (opcional, si es esperable que haya cola)
                if (ingresos == null || !ingresos.Any())
                {
                    return NotFound(new { mensaje = "No se encontraron pacientes en la cola de espera." });
                }

                return Ok(ingresos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la cola de espera de pacientes.");
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearIngresoDto dto)
        {
            using var uow = _unitOfWork.Create(false);
            try
            {
                var ingreso = new Ingreso
                {
                    IngresoId = Guid.NewGuid(),
                    PacienteId = dto.PacienteId,
                    EnfermeraId = dto.EnfermeraId,
                    FechaIngreso = dto.FechaIngreso,
                    Informe = dto.Informe,
                    NivelEmergenciaId = dto.NivelEmergenciaId,
                    Estado = dto.Estado,
                    TemperaturaC = dto.TemperaturaC,
                    FrecuenciaCardiacaLpm = dto.FrecuenciaCardiacaLpm,
                    FrecuenciaRespRpm = dto.FrecuenciaRespRpm,
                    TensionSistolicaMmHg = dto.TensionSistolicaMmHg,
                    TensionDiastolicaMmHg = dto.TensionDiastolicaMmHg
                };

                await uow.Repositorios.IngresoRepositorio.CrearAsync(ingreso);
                await uow.GuardarCambios();

                return CreatedAtAction(nameof(GetAll), new { id = ingreso.IngresoId }, ingreso);
            }
            catch (Exception ex)
            {
                await uow.CancelarCambios();
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }
    }

    // DTO para crear un ingreso
    public record CrearIngresoDto(
        Guid PacienteId,
        Guid EnfermeraId,
        DateTime FechaIngreso,
        string Informe,
        int NivelEmergenciaId,
        string Estado,
        decimal? TemperaturaC,
        decimal FrecuenciaCardiacaLpm,
        decimal FrecuenciaRespRpm,
        decimal TensionSistolicaMmHg,
        decimal TensionDiastolicaMmHg
    );
}

