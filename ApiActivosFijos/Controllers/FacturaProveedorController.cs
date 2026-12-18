using ApiActivosFijos.Interface;
using ApiActivosFijos.Interfaces;
using ApiActivosFijos.Models;
using ApiActivosFijos.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiActivosFijos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacturaProveedorController : ControllerBase
    {
        private readonly IFacturaProveedorService _facturaProveedorService;
        public FacturaProveedorController(IFacturaProveedorService facturaProveedorService)
        {
            _facturaProveedorService = facturaProveedorService;
        }
        /// <summary>
        /// Obtienes todas las facturas de proveedores 
        /// (Los datos que se visualizan en el excel de solangi)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ObtenerFacturaProveedorAsync()
        {

            var result = await _facturaProveedorService.ObtenerFacturaProveedoresAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerFacturaProveedorPorIdAsync(int id)
        {
            var result = await _facturaProveedorService.ObtenerFacturaProveedorPorIdAsync(id);
            return Ok(result);
        }
        /// <summary>
        /// Filtrar por un mes o año especifico.
        /// </summary>
        /// <response>Ejemplo:  mes: 12 y/o año: 2025 </response>
        [HttpGet("filtrarPorFecha")]
        public async Task<IActionResult> ObtenerFacturasPorMesYAño([FromQuery] int? mes, [FromQuery] int? año)
        {
            try
            {
                // Validaciones básicas
                if (mes.HasValue && (mes.Value < 1 || mes.Value > 12))
                {
                    return BadRequest("El mes debe estar entre 1 y 12");
                }

                if (año.HasValue && (año.Value < 1900 || año.Value > DateTime.Now.Year + 10))
                {
                    return BadRequest("El año debe estar entre 1900 y " + (DateTime.Now.Year + 10));
                }

                var resultado = await _facturaProveedorService.ObtenerFacturasPorMesYAñoAsync(mes, año);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        /// <summary>
        /// Filtrar por un rango de fechas especifico.
        /// </summary>
        /// <response>Ejemplo: Inicio: 2020-02-12 y Fin: 2025-07-6</response>
        [HttpGet("filtrarPorRangoFechas")]
        public async Task<IActionResult> ObtenerFacturasPorRangoFechas(
            [FromQuery] DateTime? fechaInicio,
            [FromQuery] DateTime? fechaFin)
        {
            try
            {
                // Validar que si se proporciona una fecha, se proporcionen ambas
                if ((fechaInicio.HasValue && !fechaFin.HasValue) ||
                    (!fechaInicio.HasValue && fechaFin.HasValue))
                {
                    return BadRequest("Debe proporcionar tanto fechaInicio como fechaFin");
                }

                // Validar que fechaInicio sea menor que fechaFin
                if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio > fechaFin)
                {
                    return BadRequest("La fecha de inicio debe ser anterior a la fecha de fin");
                }

                var resultado = await _facturaProveedorService.ObtenerFacturasPorRangoFechasAsync(fechaInicio, fechaFin);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
        [HttpPost]
        public async Task<IActionResult> RegistrarFacturaProveedorAsync([FromBody] FacturaProveedor facturaProveedor)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);

                }
                var resultado = await _facturaProveedorService.RegistrarFacturaProveedorAsync(facturaProveedor);
                //return CreatedAtAction(nameof(ObtenerFacturaProveedorPorIdAsync), new { id = resultado.Id }, resultado);
                return Created("Se ha registrado correctamente la factura del proveedor", resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");

            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarFacturaProveedorAsync(int id, FacturaProveedor facturaProveedor)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var resultado = await _facturaProveedorService.ActualizarFacturaProveedorAsync(id, facturaProveedor);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarFacturaProveedorAsync(int id)
        {
            try
            {
                var resultado = await _facturaProveedorService.EliminarFacturaProveedorAsync(id);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}