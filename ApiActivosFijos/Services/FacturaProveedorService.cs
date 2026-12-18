using ApiActivosFijos.DTOs;
using ApiActivosFijos.Interface;
using ApiActivosFijos.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text.Json;

namespace ApiActivosFijos.Services
{
    public class FacturaProveedorService : IFacturaProveedorService
    {
        private readonly AlegraApiService _alegraApiService;
        // Removemos la dependencia de IActivoFijoService ya que no se usa en el código comentado

        public FacturaProveedorService(AlegraApiService alegraApiService)
        {
            _alegraApiService = alegraApiService;
        }

        public async Task<string> RegistrarFacturaProveedorAsync(FacturaProveedor facturaProveedor)
        {
            try
            {
                // Especificando los campos que se enviarán al json de la api
                var alegraRequest = new
                {
                    date = facturaProveedor.Date.ToString("yyyy-MM-dd"),
                    dueDate = facturaProveedor.DueDate.ToString("yyyy-MM-dd"),
                    provider = new
                    {
                        id = facturaProveedor.IdProveedor
                    },
                    numberTemplate = new
                    {
                        number = facturaProveedor.NCF,
                        fullNumber = facturaProveedor.NCF,
                    },
                    purchases = new
                    {
                        categories = facturaProveedor.Items?.Select(item => new
                        {
                            id = item.IdCuentaContable,
                            quantity = item.Quantity,
                            price = item.Price,
                            discount = item.Descuento,
                            tax = item.IdTaxes > 0 ? new[] { new { id = item.IdTaxes } } : null,
                            observations = item.Observations
                        }).ToList()
                    }
                };

                // Usar la abstracción AlegraApiService
                var response = await _alegraApiService.PostAsync<object>("bills", alegraRequest);

                return $"Factura del proveedor registrado correctamente: {JsonSerializer.Serialize(response)}";
            }
            catch (HttpRequestException ex)
            {
                return $"Error al registrar la factura del proveedor: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }

        public async Task<string> ObtenerFacturaProveedoresAsync()
        {
            try
            {
                var response = await _alegraApiService.GetAsync<object>("bills");
                return JsonSerializer.Serialize(response);
            }
            catch (HttpRequestException ex)
            {
                return $"Error al obtener facturas de los proveedores: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }

        public async Task<string> ObtenerFacturasPorMesYAñoAsync(int? mes, int? año)
        {
            try
            {
                var response = await _alegraApiService.GetAsync<object>("bills");

                if (response == null)
                    return "[]";

                var jsonString = JsonSerializer.Serialize(response);
                var facturas = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(jsonString);

                if (facturas == null || !facturas.Any())
                    return "[]";

                var filtradas = facturas.Where(factura =>
                {
                    if (!factura.ContainsKey("date") || factura["date"] == null)
                        return false;

                    var fechaString = factura["date"].ToString();

                    if (!DateTime.TryParse(fechaString, out DateTime fecha))
                        return false;

                    bool cumpleMes = !mes.HasValue || fecha.Month == mes.Value;
                    bool cumpleAño = !año.HasValue || fecha.Year == año.Value;

                    return cumpleMes && cumpleAño;
                }).ToList();

                return JsonSerializer.Serialize(filtradas);
            }
            catch (JsonException ex)
            {
                return $"Error al procesar los datos: {ex.Message}";
            }
            catch (HttpRequestException ex)
            {
                return $"Error al obtener facturas de los proveedores: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado al filtrar por mes/año: {ex.Message}";
            }
        }

        public async Task<string> ObtenerFacturasPorRangoFechasAsync(DateTime? fechaInicio, DateTime? fechaFin)
        {
            try
            {
                var response = await _alegraApiService.GetAsync<object>("bills");

                if (response == null)
                    return "[]";

                var jsonString = JsonSerializer.Serialize(response);
                var facturas = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(jsonString);

                if (facturas == null || !facturas.Any())
                    return "[]";

                var filtradas = facturas.Where(factura =>
                {
                    if (!factura.ContainsKey("date") || factura["date"] == null)
                        return false;

                    var fechaString = factura["date"].ToString();

                    if (!DateTime.TryParse(fechaString, out DateTime fecha))
                        return false;

                    if (!fechaInicio.HasValue && !fechaFin.HasValue)
                        return true;

                    bool cumpleRango = true;
                    if (fechaInicio.HasValue)
                        cumpleRango = fecha >= fechaInicio.Value;

                    if (fechaFin.HasValue && cumpleRango)
                        cumpleRango = fecha <= fechaFin.Value;

                    return cumpleRango;
                }).ToList();

                return JsonSerializer.Serialize(filtradas);
            }
            catch (JsonException ex)
            {
                return $"Error al procesar los datos: {ex.Message}";
            }
            catch (HttpRequestException ex)
            {
                return $"Error al obtener facturas de los proveedores: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado al filtrar por rango de fechas: {ex.Message}";
            }
        }

        public async Task<List<FacturaProveedor>> ObtenerFacturasFiltradas(int? mes, int? año)
        {
            try
            {
                var response = await _alegraApiService.GetAsync<List<FacturaProveedor>>("bills");

                if (response == null || !response.Any())
                    return new List<FacturaProveedor>();

                return response.Where(factura =>
                {
                    bool cumpleMes = !mes.HasValue || factura.Date.Month == mes.Value;
                    bool cumpleAño = !año.HasValue || factura.Date.Year == año.Value;
                    return cumpleMes && cumpleAño;
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener facturas filtradas: {ex.Message}");
            }
        }

        public async Task<string> ObtenerFacturaProveedorPorIdAsync(int id)
        {
            try
            {
                var response = await _alegraApiService.GetAsync<object>($"bills/{id}");
                return JsonSerializer.Serialize(response);
            }
            catch (HttpRequestException ex)
            {
                return $"Error al obtener la factura del proveedor: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }

        public async Task<string> ActualizarFacturaProveedorAsync(int id, FacturaProveedor facturaProveedor)
        {
            try
            {
                var alegraRequest = new
                {
                    date = facturaProveedor.Date.ToString("yyyy-MM-dd"),
                    dueDate = facturaProveedor.DueDate.ToString("yyyy-MM-dd"),
                    provider = new
                    {
                        id = facturaProveedor.IdProveedor
                    },
                    numberTemplate = new
                    {
                        number = facturaProveedor.NCF,
                        fullNumber = facturaProveedor.NCF,
                    },
                    purchases = new
                    {
                        categories = facturaProveedor.Items?.Select(item => new
                        {
                            id = item.IdCuentaContable,
                            quantity = item.Quantity,
                            price = item.Price,
                            discount = item.Descuento,
                            tax = item.IdTaxes > 0 ? new[] { new { id = item.IdTaxes } } : null,
                            observations = item.Observations
                        }).ToList()
                    }
                };

                var response = await _alegraApiService.PutAsync<object>($"bills/{id}", alegraRequest);
                return $"Proveedor actualizado correctamente: {JsonSerializer.Serialize(response)}";
            }
            catch (HttpRequestException ex)
            {
                return $"Error al actualizar la factura del proveedor: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }

        public async Task<string> EliminarFacturaProveedorAsync(int id)
        {
            try
            {
                var eliminado = await _alegraApiService.DeleteAsync($"bills/{id}");
                return eliminado
                    ? "Factura del proveedor eliminada correctamente"
                    : "Error al eliminar la factura del proveedor";
            }
            catch (HttpRequestException ex)
            {
                return $"Error al eliminar la factura del proveedor: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Error inesperado: {ex.Message}";
            }
        }
    }
}