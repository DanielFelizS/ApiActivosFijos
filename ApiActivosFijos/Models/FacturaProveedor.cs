using ActivosFijosApi.Services;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class FacturaProveedor
{
    [JsonIgnore] public int Id { get; set; }
    [Required] public string NCF { get; set; }
    [Required] public DateTime Date { get; set; }
    [Required] public DateTime DueDate { get; set; }
    [Required] public int IdProveedor { get; set; }

    public List<DetalleFactura> Items { get; set; }

    // Solo visualización interna
    [JsonIgnore] public decimal Total => Items?.Sum(i => i.Total) ?? 0;
    [JsonIgnore] public decimal? TotalPaid { get; set; }
    [JsonIgnore] public string Status { get; set; }
    [JsonIgnore] public DateTime? CreatedTime { get; set; } = DateTime.UtcNow;
    [JsonIgnore] public DateTime? UpdatedTime { get; set; } = DateTime.UtcNow;
}
