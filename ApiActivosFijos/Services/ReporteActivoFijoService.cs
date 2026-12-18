using ApiActivosFijos.DTOs;
using ApiActivosFijos.Interface;
using System.Text.Json;

namespace ApiActivosFijos.Services
{
    public class ReporteActivoFijoService
    {
        private readonly IFacturaProveedorService _facturaService;
        private readonly Dictionary<string, (int VidaUtil, decimal PorcentajeAnual)> _categoriasDepreciacion;

        public ReporteActivoFijoService(IFacturaProveedorService facturaService)
        {
            _facturaService = facturaService;
            _categoriasDepreciacion = InicializarCategoriasDepreciacion();
        }

        private Dictionary<string, (int VidaUtil, decimal PorcentajeAnual)> InicializarCategoriasDepreciacion()
        {
            return new Dictionary<string, (int VidaUtil, decimal PorcentajeAnual)>
            {
                // Equipos de computación - 4 años (25% anual)
                { "computadora", (4, 25m) },
                { "laptop", (4, 25m) },
                { "pc", (4, 25m) },
                { "servidor", (4, 25m) },
                { "impresora", (4, 25m) },
                { "scanner", (4, 25m) },
                { "monitor", (4, 25m) },
                { "mouse", (4, 25m) },
                { "teclado", (4, 25m) },
                { "router", (4, 25m) },
                { "switch", (4, 25m) },
                { "telefono", (4, 25m) },
                { "tablet", (4, 25m) },
                { "smartphone", (4, 25m) },
                
                // Vehículos - 5 años (20% anual)
                { "vehiculo", (5, 20m) },
                { "carro", (5, 20m) },
                { "auto", (5, 20m) },
                { "camion", (5, 20m) },
                { "camioneta", (5, 20m) },
                { "motocicleta", (5, 20m) },
                { "moto", (5, 20m) },
                { "jeep", (5, 20m) },
                
                // Muebles y enseres - 4 años (25% anual)
                { "escritorio", (4, 25m) },
                { "mesa", (4, 25m) },
                { "silla", (4, 25m) },
                { "sofa", (4, 25m) },
                { "estante", (4, 25m) },
                { "archivador", (4, 25m) },
                { "gabinete", (4, 25m) },
                { "mueble", (4, 25m) },
                
                // Equipos de oficina - 4 años (25% anual)
                { "fax", (4, 25m) },
                { "fotocopiadora", (4, 25m) },
                { "trituradora", (4, 25m) },
                { "calculadora", (4, 25m) },
                { "reloj", (4, 25m) },
                
                // Equipos eléctricos - 7 años (14.29% anual)
                { "aire", (7, 14.29m) },
                { "acondicionado", (7, 14.29m) },
                { "ventilador", (7, 14.29m) },
                { "refrigerador", (7, 14.29m) },
                { "nevera", (7, 14.29m) },
                { "microondas", (7, 14.29m) },
                { "cafetera", (7, 14.29m) },
                { "dispensador", (7, 14.29m) },
                
                // Maquinaria - 5 años (20% anual)
                { "maquina", (5, 20m) },
                { "equipo", (5, 20m) },
                { "herramienta", (5, 20m) },
                { "taladro", (5, 20m) },
                { "sierra", (5, 20m) },
                { "soldadora", (5, 20m) },
                { "compresor", (5, 20m) },
                { "generador", (5, 20m) },
                
                // Equipos médicos - 7 años (14.29% anual)
                { "medico", (7, 14.29m) },
                { "quirurgico", (7, 14.29m) },
                { "dental", (7, 14.29m) },
                { "rayos", (7, 14.29m) },
                { "ultrasonido", (7, 14.29m) },
                
                // Instalaciones - 20 años (5% anual)
                { "instalacion", (20, 5m) },
                { "construccion", (20, 5m) },
                { "obra", (20, 5m) },
                { "remodelacion", (20, 5m) },
                { "mejora", (20, 5m) }
            };
        }

        public async Task<List<ReporteActivoFijoDTO>> ObtenerReporteActivosFijosAsync()
        {
            try
            {
                var facturasJson = await _facturaService.ObtenerFacturaProveedoresAsync();

                // Deserializar como JsonElement para manejar la estructura dinámica
                var facturasElement = JsonSerializer.Deserialize<JsonElement>(facturasJson);

                var reporte = new List<ReporteActivoFijoDTO>();

                if (facturasElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var facturaElement in facturasElement.EnumerateArray())
                    {
                        var itemsReporte = ProcesarFactura(facturaElement);
                        reporte.AddRange(itemsReporte);
                    }
                }

                return reporte.OrderBy(r => r.FechaFactura).ThenBy(r => r.NombreProveedor).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar reporte de activos fijos: {ex.Message}");
            }
        }

        public async Task<ResumenReporteDTO> ObtenerResumenReporteAsync()
        {
            try
            {
                var reporte = await ObtenerReporteActivosFijosAsync();

                return new ResumenReporteDTO
                {
                    TotalRegistros = reporte.Count,
                    TotalValorNeto = reporte.Sum(r => r.ValorNeto),
                    TotalDepreciacionAcumulada = reporte.Sum(r => r.DepreciacionAcumulada),
                    TotalValorEnLibros = reporte.Sum(r => r.ValorEnLibros),
                    TotalDepreciacionPendiente = reporte.Sum(r => r.DepreciacionPendiente),
                    PorcentajeDepreciacionTotal = reporte.Sum(r => r.ValorNeto) > 0 ?
                        Math.Round(reporte.Sum(r => r.DepreciacionAcumulada) / reporte.Sum(r => r.ValorNeto) * 100, 2) : 0,

                    ResumenPorCategoria = reporte.GroupBy(r => r.CategoriaDepreciacion)
                        .Select(g => new ResumenPorCategoriaDTO
                        {
                            Categoria = g.Key,
                            CantidadItems = g.Count(),
                            ValorNeto = g.Sum(r => r.ValorNeto),
                            DepreciacionAcumulada = g.Sum(r => r.DepreciacionAcumulada),
                            ValorEnLibros = g.Sum(r => r.ValorEnLibros),
                            PorcentajeDelTotal = reporte.Sum(r => r.ValorNeto) > 0 ?
                                Math.Round(g.Sum(r => r.ValorNeto) / reporte.Sum(r => r.ValorNeto) * 100, 2) : 0,
                            VidaUtilPromedio = (int)Math.Round(g.Average(r => r.VidaUtilAnios))
                        }).OrderByDescending(r => r.ValorNeto).ToList(),

                    ResumenPorProveedor = reporte.GroupBy(r => new { r.ProveedorId, r.NombreProveedor, r.RNCProveedor })
                        .Select(g => new ResumenPorProveedorDTO
                        {
                            NombreProveedor = g.Key.NombreProveedor,
                            RNCProveedor = g.Key.RNCProveedor,
                            CantidadFacturas = g.Select(r => r.FacturaId).Distinct().Count(),
                            CantidadItems = g.Count(),
                            ValorNeto = g.Sum(r => r.ValorNeto),
                            DepreciacionAcumulada = g.Sum(r => r.DepreciacionAcumulada),
                            ValorEnLibros = g.Sum(r => r.ValorEnLibros),
                            PorcentajeDelTotal = reporte.Sum(r => r.ValorNeto) > 0 ?
                                Math.Round(g.Sum(r => r.ValorNeto) / reporte.Sum(r => r.ValorNeto) * 100, 2) : 0,
                            PrimeraCompra = g.Min(r => r.FechaFactura),
                            UltimaCompra = g.Max(r => r.FechaFactura)
                        }).OrderByDescending(r => r.ValorNeto).ToList(),

                    ResumenPorAno = reporte.GroupBy(r => r.FechaFactura.Year)
                        .Select(g => new ResumenPorAnoDTO
                        {
                            Ano = g.Key,
                            CantidadAdquisiciones = g.Count(),
                            ValorAdquisiciones = g.Sum(r => r.ValorNeto),
                            DepreciacionDelAno = g.Sum(r => r.DepreciacionAnual),
                            ValorEnLibrosActual = g.Sum(r => r.ValorEnLibros),
                            PorcentajeDelTotal = reporte.Sum(r => r.ValorNeto) > 0 ?
                                Math.Round(g.Sum(r => r.ValorNeto) / reporte.Sum(r => r.ValorNeto) * 100, 2) : 0
                        }).OrderBy(r => r.Ano).ToList(),

                    ResumenPorEstado = reporte.GroupBy(r => r.EstadoDepreciacion)
                        .Select(g => new ResumenPorEstadoDTO
                        {
                            Estado = g.Key,
                            CantidadItems = g.Count(),
                            ValorNeto = g.Sum(r => r.ValorNeto),
                            ValorEnLibros = g.Sum(r => r.ValorEnLibros),
                            PorcentajeDelTotal = reporte.Sum(r => r.ValorNeto) > 0 ?
                                Math.Round(g.Sum(r => r.ValorNeto) / reporte.Sum(r => r.ValorNeto) * 100, 2) : 0
                        }).OrderByDescending(r => r.ValorNeto).ToList()
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al generar resumen del reporte: {ex.Message}");
            }
        }

        private List<ReporteActivoFijoDTO> ProcesarFactura(JsonElement facturaElement)
        {
            var items = new List<ReporteActivoFijoDTO>();

            try
            {
                // Extraer datos básicos de la factura
                var facturaId = ObtenerEntero(facturaElement, "id");
                var ncf = ObtenerTexto(facturaElement, "numberTemplate", "number");
                var fechaFactura = ObtenerFecha(facturaElement, "date");
                var fechaVencimiento = ObtenerFecha(facturaElement, "dueDate");

                // Extraer datos del proveedor
                var proveedorElement = ObtenerElemento(facturaElement, "provider");
                var proveedorId = ObtenerEntero(proveedorElement, "id");
                var nombreProveedor = ObtenerTexto(proveedorElement, "name");
                var rncProveedor = ObtenerTexto(proveedorElement, "identification");

                // Extraer items de la factura
                var purchasesElement = ObtenerElemento(facturaElement, "purchases");
                var categoriesElement = ObtenerElemento(purchasesElement, "categories");

                if (categoriesElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var categoryElement in categoriesElement.EnumerateArray())
                    {
                        var cantidad = ObtenerDecimal(categoryElement, "quantity");
                        var precioUnitario = ObtenerDecimal(categoryElement, "price");
                        var descuento = ObtenerDecimal(categoryElement, "discount");

                        var item = new ReporteActivoFijoDTO
                        {
                            FacturaId = facturaId,
                            NCF = ncf,
                            FechaFactura = fechaFactura,
                            FechaVencimiento = fechaVencimiento,
                            ProveedorId = proveedorId,
                            NombreProveedor = nombreProveedor,
                            RNCProveedor = rncProveedor,
                            ItemId = ObtenerEntero(categoryElement, "id"),
                            Descripcion = ObtenerTexto(categoryElement, "observations"),
                            Cantidad = cantidad,
                            PrecioUnitario = precioUnitario,
                            Descuento = descuento,
                            CuentaContable = ObtenerTexto(categoryElement, "name"),
                            Impuesto = ObtenerImpuesto(categoryElement)
                        };

                        // Clasificar automáticamente para depreciación
                        var clasificacion = ClasificarParaDepreciacion(item.Descripcion);
                        item.CategoriaDepreciacion = clasificacion.Categoria;
                        item.VidaUtilAnios = clasificacion.VidaUtil;
                        item.PorcentajeDepreciacionAnual = clasificacion.PorcentajeAnual;

                        // No necesitamos llamar CalcularDepreciacion porque 
                        // el DTO calcula automáticamente todas las propiedades

                        items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log del error pero continúa procesando
                Console.WriteLine($"Error procesando factura: {ex.Message}");
            }

            return items;
        }

        // Ya no necesitamos este método porque el DTO calcula automáticamente
        // todas las propiedades usando sus getters calculados

        private (string Categoria, int VidaUtil, decimal PorcentajeAnual) ClasificarParaDepreciacion(string descripcion)
        {
            var descripcionLower = descripcion.ToLower();

            foreach (var kvp in _categoriasDepreciacion)
            {
                if (descripcionLower.Contains(kvp.Key))
                {
                    var nombreCategoria = kvp.Key switch
                    {
                        var k when k.Contains("computadora") || k.Contains("pc") || k.Contains("laptop") || k.Contains("servidor") || k.Contains("impresora") || k.Contains("scanner") || k.Contains("monitor") || k.Contains("mouse") || k.Contains("teclado") || k.Contains("router") || k.Contains("switch") || k.Contains("telefono") || k.Contains("tablet") || k.Contains("smartphone") => "Equipos de Computación",
                        var k when k.Contains("vehiculo") || k.Contains("carro") || k.Contains("auto") || k.Contains("camion") || k.Contains("camioneta") || k.Contains("motocicleta") || k.Contains("moto") || k.Contains("jeep") => "Vehículos",
                        var k when k.Contains("escritorio") || k.Contains("mesa") || k.Contains("silla") || k.Contains("sofa") || k.Contains("estante") || k.Contains("archivador") || k.Contains("gabinete") || k.Contains("mueble") => "Muebles y Enseres",
                        var k when k.Contains("aire") || k.Contains("acondicionado") || k.Contains("ventilador") || k.Contains("refrigerador") || k.Contains("nevera") || k.Contains("microondas") || k.Contains("cafetera") || k.Contains("dispensador") => "Equipos Eléctricos",
                        var k when k.Contains("maquina") || k.Contains("herramienta") || k.Contains("taladro") || k.Contains("sierra") || k.Contains("soldadora") || k.Contains("compresor") || k.Contains("generador") => "Maquinaria",
                        var k when k.Contains("medico") || k.Contains("quirurgico") || k.Contains("dental") || k.Contains("rayos") || k.Contains("ultrasonido") => "Equipos Médicos",
                        var k when k.Contains("instalacion") || k.Contains("construccion") || k.Contains("obra") || k.Contains("remodelacion") || k.Contains("mejora") => "Instalaciones",
                        _ => "Equipos de Oficina"
                    };

                    return (nombreCategoria, kvp.Value.VidaUtil, kvp.Value.PorcentajeAnual);
                }
            }

            return ("Equipos de Oficina", 4, 25m); // Categoría por defecto
        }

        // Métodos auxiliares para extraer datos del JsonElement
        private string ObtenerTexto(JsonElement element, params string[] path)
        {
            try
            {
                var current = element;
                foreach (var prop in path)
                {
                    if (current.TryGetProperty(prop, out var next))
                        current = next;
                    else
                        return string.Empty;
                }
                return current.GetString() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private int ObtenerEntero(JsonElement element, string property)
        {
            try
            {
                return element.TryGetProperty(property, out var prop) ? prop.GetInt32() : 0;
            }
            catch
            {
                return 0;
            }
        }

        private decimal ObtenerDecimal(JsonElement element, string property)
        {
            try
            {
                if (element.TryGetProperty(property, out var prop))
                {
                    return prop.ValueKind == JsonValueKind.Number ? prop.GetDecimal() : 0m;
                }
                return 0m;
            }
            catch
            {
                return 0m;
            }
        }

        private DateTime ObtenerFecha(JsonElement element, string property)
        {
            try
            {
                var fechaString = ObtenerTexto(element, property);
                return DateTime.TryParse(fechaString, out var fecha) ? fecha : DateTime.MinValue;
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        private JsonElement ObtenerElemento(JsonElement element, string property)
        {
            try
            {
                return element.TryGetProperty(property, out var prop) ? prop : new JsonElement();
            }
            catch
            {
                return new JsonElement();
            }
        }

        private decimal ObtenerImpuesto(JsonElement element)
        {
            try
            {
                if (element.TryGetProperty("tax", out var taxElement) && taxElement.ValueKind == JsonValueKind.Array)
                {
                    var firstTax = taxElement.EnumerateArray().FirstOrDefault();
                    return ObtenerDecimal(firstTax, "rate");
                }
                return 0m;
            }
            catch
            {
                return 0m;
            }
        }
    }
}