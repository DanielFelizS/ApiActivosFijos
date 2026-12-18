using ApiActivosFijos.Models;

namespace ApiActivosFijos.Interfaces
{
    public interface IProveedorService
    {
        Task<string> RegistrarProveedorAsync(Proveedor proveedor);
        Task<string> ObtenerProveedoresAsync();
        Task<string> ObtenerProveedorPorIdAsync(int id);
        Task<string> ActualizarProveedorAsync(int id, Proveedor proveedor);
        Task<string> EliminarProveedorAsync(int id);
    }
}