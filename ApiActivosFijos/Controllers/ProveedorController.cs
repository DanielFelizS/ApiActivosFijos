using ApiActivosFijos.Interfaces;
using ApiActivosFijos.Models;
using ApiActivosFijos.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiActivosFijos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedorController : ControllerBase
    {
        private readonly IProveedorService _proveedorService;
        public ProveedorController(IProveedorService proveedorService)
        {
            _proveedorService = proveedorService;
        }
        /// <summary>
        /// Obtiene todos los Proveedores (Contactos)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ObtenerProveedoresAsync()
        {
            var result = await _proveedorService.ObtenerProveedoresAsync();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerProveedorPorId(int id)
        {
            var result = await _proveedorService.ObtenerProveedorPorIdAsync(id);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> RegistrarProveedorAsync([FromBody] Proveedor proveedor)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var resultado = await _proveedorService.RegistrarProveedorAsync(proveedor);
                return CreatedAtAction(nameof(ObtenerProveedorPorId), new { id = "nuevo" }, resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}"); 
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarProveedorAsync(int id, Proveedor proveedor)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var resultado = await _proveedorService.ActualizarProveedorAsync(id, proveedor);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarProveedorAsync(int id)
        {
            try
            {
                var resultado = await _proveedorService.EliminarProveedorAsync(id);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}
