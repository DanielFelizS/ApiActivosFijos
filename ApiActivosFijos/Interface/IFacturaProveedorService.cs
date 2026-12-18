using ApiActivosFijos.Models;

namespace ApiActivosFijos.Interface
{
    public interface IFacturaProveedorService
    {
        Task<string> RegistrarFacturaProveedorAsync(FacturaProveedor facturaProveedor);
        Task<string> ObtenerFacturaProveedoresAsync();
        Task<string> ObtenerFacturaProveedorPorIdAsync(int id);
        Task<string> ActualizarFacturaProveedorAsync(int id, FacturaProveedor facturaProveedor);
        Task<string> EliminarFacturaProveedorAsync(int id);

        // Métodos de filtrado
        Task<string> ObtenerFacturasPorMesYAñoAsync(int? mes, int? año);
        Task<string> ObtenerFacturasPorRangoFechasAsync(DateTime? fechaInicio, DateTime? fechaFin);

        // Método adicional que retorna objetos tipados
        Task<List<FacturaProveedor>> ObtenerFacturasFiltradas(int? mes, int? año);
    }
}