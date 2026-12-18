using ApiActivosFijos.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ActivosFijosApi.Services
{
    public class DetalleFactura
    {
        [Required] public int IdCuentaContable { get; set; }
        [Required] public int Quantity { get; set; }
        [Required] public decimal Price { get; set; }
        public int? Descuento { get; set; } = 0;
        public int IdTaxes { get; set; } // Ref al ID del impuesto
        public string? Observations { get; set; }

        [JsonIgnore] public decimal Total => (decimal)(Quantity * Price - (Descuento ?? 0));
    }
}