using System.Text.Json;
using ApiActivosFijos.Models;
using ApiActivosFijos.Interfaces;

namespace ApiActivosFijos.Services
{
    public class ProveedorService : IProveedorService
    {
        private readonly AlegraApiService _alegraApiService;

        public ProveedorService(AlegraApiService alegraApiService)
        {
            _alegraApiService = alegraApiService;
        }

        public async Task<string> RegistrarProveedorAsync(Proveedor proveedor)
        {
            try
            {
                var alegraRequest = new
                {
                    name = proveedor.Name,
                    identification = proveedor.RNC,
                    phonePrimary = proveedor.Telefono,
                    email = proveedor.Email,
                    type = new[] { "provider" },
                    address = new
                    {
                        province = proveedor.Address?.Province,
                        municipality = proveedor.Address?.Municipality
                    },
                    country = "República Dominicana",
                    identificationObject = new {
                    type = "RNC",
                    number = proveedor.RNC
                    }
                };

                // Usar la abstracción AlegraApiService
                var response = await _alegraApiService.PostAsync<object>("contacts", alegraRequest);

                return $"Proveedor registrado correctamente: {JsonSerializer.Serialize(response)}";
            }
            catch (HttpRequestException ex)
            {
                return $"Error al registrar proveedor: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }

        // Método adicional para obtener todos los proveedores
        public async Task<string> ObtenerProveedoresAsync()
        {
            try
            {
                var response = await _alegraApiService.GetAsync<object>("contacts?type=provider");
                return JsonSerializer.Serialize(response);
            }
            catch (HttpRequestException ex)
            {
                return $"Error al obtener proveedores: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }

        // Método adicional para obtener un proveedor específico
        public async Task<string> ObtenerProveedorPorIdAsync(int id)
        {
            try
            {
                var response = await _alegraApiService.GetAsync<object>($"contacts/{id}");
                return JsonSerializer.Serialize(response);
            }
            catch (HttpRequestException ex)
            {
                return $"Error al obtener proveedor: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }

        // Método adicional para actualizar un proveedor
        public async Task<string> ActualizarProveedorAsync(int id, Proveedor proveedor)
        {
            try
            {
                var alegraRequest = new
                {
                    name = proveedor.Name,
                    identification = proveedor.RNC,
                    mobile = proveedor.Telefono,
                    email = proveedor.Email,
                    type = new[] { "provider" },
                    address = new
                    {
                        province = proveedor.Address?.Province,
                        municipality = proveedor.Address?.Municipality
                    },
                    country = "República Dominicana",
                    identificationObject = new
                    {
                        type = "RNC",
                        number = proveedor.RNC
                    }

                };

                var response = await _alegraApiService.PutAsync<object>($"contacts/{id}", alegraRequest);
                return $"Proveedor actualizado correctamente: {JsonSerializer.Serialize(response)}";
            }
            catch (HttpRequestException ex)
            {
                return $"Error al actualizar proveedor: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }

        // Método adicional para eliminar un proveedor
        public async Task<string> EliminarProveedorAsync(int id)
        {
            try
            {
                var eliminado = await _alegraApiService.DeleteAsync($"contacts/{id}");
                return eliminado
                    ? "Proveedor eliminado correctamente"
                    : "Error al eliminar proveedor";
            }
            catch (HttpRequestException ex)
            {
                return $"Error al eliminar proveedor: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }
    }
}