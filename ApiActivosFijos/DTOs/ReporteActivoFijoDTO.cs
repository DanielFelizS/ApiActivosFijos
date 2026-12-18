using ApiActivosFijos.DTOs;
using ApiActivosFijos.Interface;
using ApiActivosFijos.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ApiActivosFijos.DTOs
{
    public class ReporteActivoFijoDTO
    {
        // Datos de la factura
        public int FacturaId { get; set; }
        public string NCF { get; set; } = string.Empty;
        public DateTime FechaFactura { get; set; }
        public DateTime FechaVencimiento { get; set; }

        // Datos del proveedor
        public int ProveedorId { get; set; }
        public string NombreProveedor { get; set; } = string.Empty;
        public string RNCProveedor { get; set; } = string.Empty;

        // Datos del item
        public int ItemId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Descuento { get; set; } // Porcentaje de descuento
        public string CuentaContable { get; set; } = string.Empty;
        public decimal Impuesto { get; set; }

        // Clasificación automática para depreciación
        public string CategoriaDepreciacion { get; set; } = string.Empty;
        public int VidaUtilAnios { get; set; }
        public decimal PorcentajeDepreciacionAnual { get; set; }

        // Cálculo correcto del valor neto
        public decimal ValorNeto
        {
            get
            {
                var valorBruto = PrecioUnitario * Cantidad;
                var montoDescuento = valorBruto * (Descuento / 100);
                return Math.Round(valorBruto - montoDescuento, 2);
            }

        }

        // Cálculos de depreciación corregidos
        public decimal DepreciacionAnual
        {
            get
            {
                if (VidaUtilAnios == 0) return 0;
                return Math.Round(ValorNeto / VidaUtilAnios, 2);
            }
        }
        
        public int AnosTranscurridos
        {
            get
            {
                var fechaActual = DateTime.Now;
                var diferencia = fechaActual - FechaFactura;
                return Math.Max(0, (int)Math.Floor(diferencia.TotalDays / 365.25)); // Uso 365.25 para considerar años bisiestos
            }
        }

        public int AnosDepreciacion
        {
            get
            {
                return Math.Min(AnosTranscurridos, VidaUtilAnios);
            }
        }

        public decimal DepreciacionAcumulada
        {
            get
            {
                return Math.Round(DepreciacionAnual * AnosDepreciacion, 2);
            }
        }

        public decimal ValorEnLibros
        {
            get
            {
                var valorCalculado = ValorNeto - DepreciacionAcumulada;
                // Si está totalmente depreciado, el valor en libros debe ser 0
                return AnosDepreciacion >= VidaUtilAnios ? 0 : Math.Round(Math.Max(0, valorCalculado), 2);
            }
        }

        public string EstadoDepreciacion
        {
            get
            {
                if (AnosTranscurridos == 0)
                    return "Sin Depreciar";
                else if (AnosTranscurridos >= VidaUtilAnios)
                    return "Totalmente Depreciado";
                else
                    return "Parcialmente Depreciado";
            }
        }

        // Fechas calculadas
        public DateTime FechaFinDepreciacion => FechaFactura.AddYears(VidaUtilAnios);

        public bool YaDepreciado => DateTime.Now >= FechaFinDepreciacion;

        // Propiedades adicionales útiles para reportes
        public decimal PorcentajeDepreciado
        {
            get
            {
                if (VidaUtilAnios == 0) return 0;
                var porcentaje = (decimal)AnosDepreciacion / VidaUtilAnios * 100;
                return Math.Round(Math.Min(100, porcentaje), 2);
            }
        }

        public int AnosRestantes
        {
            get
            {
                return Math.Max(0, VidaUtilAnios - AnosTranscurridos);
            }
        }

        public decimal DepreciacionPendiente
        {
            get
            {
                return Math.Round(ValorNeto - DepreciacionAcumulada, 2);
            }
        }
    }

    public class ResumenReporteDTO
    {
        public int TotalRegistros { get; set; }
        public decimal TotalValorNeto { get; set; }
        public decimal TotalDepreciacionAcumulada { get; set; }
        public decimal TotalValorEnLibros { get; set; }
        public decimal TotalDepreciacionPendiente { get; set; }
        public decimal PorcentajeDepreciacionTotal { get; set; }
        public List<ResumenPorCategoriaDTO> ResumenPorCategoria { get; set; } = new();
        public List<ResumenPorProveedorDTO> ResumenPorProveedor { get; set; } = new();
        public List<ResumenPorAnoDTO> ResumenPorAno { get; set; } = new();
        public List<ResumenPorEstadoDTO> ResumenPorEstado { get; set; } = new();
    }

    public class ResumenPorCategoriaDTO
    {
        public string Categoria { get; set; } = string.Empty;
        public int CantidadItems { get; set; }
        public decimal ValorNeto { get; set; }
        public decimal DepreciacionAcumulada { get; set; }
        public decimal ValorEnLibros { get; set; }
        public decimal PorcentajeDelTotal { get; set; }
        public int VidaUtilPromedio { get; set; }
    }

    public class ResumenPorProveedorDTO
    {
        public string NombreProveedor { get; set; } = string.Empty;
        public string RNCProveedor { get; set; } = string.Empty;
        public int CantidadFacturas { get; set; }
        public int CantidadItems { get; set; }
        public decimal ValorNeto { get; set; }
        public decimal DepreciacionAcumulada { get; set; }
        public decimal ValorEnLibros { get; set; }
        public decimal PorcentajeDelTotal { get; set; }
        public DateTime PrimeraCompra { get; set; }
        public DateTime UltimaCompra { get; set; }
    }

    public class ResumenPorAnoDTO
    {
        public int Ano { get; set; }
        public int CantidadAdquisiciones { get; set; }
        public decimal ValorAdquisiciones { get; set; }
        public decimal DepreciacionDelAno { get; set; }
        public decimal ValorEnLibrosActual { get; set; }
        public decimal PorcentajeDelTotal { get; set; }
    }

    public class ResumenPorEstadoDTO
    {
        public string Estado { get; set; } = string.Empty;
        public int CantidadItems { get; set; }
        public decimal ValorNeto { get; set; }
        public decimal ValorEnLibros { get; set; }
        public decimal PorcentajeDelTotal { get; set; }
    }
}