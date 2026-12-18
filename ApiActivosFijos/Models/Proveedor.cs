using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiActivosFijos.Models
{
    public class Proveedor
    {
        [JsonIgnore]
        public string Id { get; set; }
        [JsonIgnore]
        public string Uuid { get; set; }
        [Required(ErrorMessage = "El nombre del proveedor es requerido")]
        public string Name { get; set; }
        [Required(ErrorMessage = "El RNC es requerido")]
        public string RNC { get; set; }       // ← Mapea a "identification"
        [Phone(ErrorMessage = "El número de teléfono no es válido")]
        public string Telefono { get; set; }
        [EmailAddress(ErrorMessage="El email no es válido")]
        [Required(ErrorMessage = "El email del proveedor es requerido")]
        public string Email { get; set; }
        [JsonIgnore]
        public string Status { get; set; }
        [JsonIgnore]
        public List<string> Type { get; set; } = new() { "provider" };
        public Address Address { get; set; }
        [JsonIgnore]
        public DateTime CreatedAt { get; set; }
        [JsonIgnore]
        public DateTime UpdatedAt { get; set; }
    }

    public class Address
    {
        [StringLength(50, ErrorMessage = "La provincia no deberia tener mas de 50 caracteres")]
        public string Province { get; set; }
        [StringLength(50, ErrorMessage = "El municipio no deberia tener mas de 50 caracteres")]
        public string Municipality { get; set; }
    }
}
