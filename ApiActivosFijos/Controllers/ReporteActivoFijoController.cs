using ApiActivosFijos.DTOs;
using ApiActivosFijos.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiActivosFijos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReporteActivosFijosController : ControllerBase
    {
        private readonly ReporteActivoFijoService _service;

        public ReporteActivosFijosController(ReporteActivoFijoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerReporteActivosFijos()
        {
            try
            {
                var reporte = await _service.ObtenerReporteActivosFijosAsync();
                return Ok(reporte);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error al generar reporte de activos fijos",
                    error = ex.Message
                });
            }
        }
        /// <summary>
        /// Obtiene un resumen del total del monto y las depreciaciones de todos los años que tenga registrado
        /// </summary>
        /// <returns>Ejemplos:</returns>
        /// <returns>Inicio: 2020-02-12</returns>
        /// <returns>Fin: 2025-07-6</returns>
        [HttpGet("resumen")]
        public async Task<IActionResult> ObtenerResumenReporte()
        {
            try
            {
                var resumen = await _service.ObtenerResumenReporteAsync();
                return Ok(resumen);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error al generar resumen del reporte",
                    error = ex.Message
                });
            }
        }
    }
}