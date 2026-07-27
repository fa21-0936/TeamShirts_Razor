using TeamShirts_Razor.Models;

namespace TeamShirts_Razor.Interfaces
{
    public interface IApiService
    {
        Task<List<Camiseta>> ObtenerCamisetasAsync();

        Task<Camiseta?> ObtenerCamisetaPorIdAsync(int id);

        Task<bool> CrearCamisetaAsync(Camiseta camiseta);

        Task<bool> ActualizarCamisetaAsync(Camiseta camiseta);

        Task<bool> EliminarCamisetaAsync(int id);

        Task<List<Categoria>> ObtenerCategoriasAsync();
    }
}