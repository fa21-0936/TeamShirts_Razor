using System.Net.Http.Json;
using TeamShirts_Razor.Interfaces;
using TeamShirts_Razor.Models;

namespace TeamShirts_Razor.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<List<Camiseta>> ObtenerCamisetasAsync()
        {
            var camisetas = await _httpClient.GetFromJsonAsync<List<Camiseta>>("Camisetas");

            return camisetas ?? new List<Camiseta>();
        }

        public async Task<Camiseta?> ObtenerCamisetaPorIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Camiseta>($"Camisetas/{id}");
        }

        public async Task<bool> CrearCamisetaAsync(Camiseta camiseta)
        {
            HttpResponseMessage respuesta =
                await _httpClient.PostAsJsonAsync("Camisetas", camiseta);

            return respuesta.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarCamisetaAsync(Camiseta camiseta)
        {
            HttpResponseMessage respuesta =
                await _httpClient.PutAsJsonAsync($"Camisetas/{camiseta.Id}", camiseta);

            return respuesta.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarCamisetaAsync(int id)
        {
            HttpResponseMessage respuesta =
                await _httpClient.DeleteAsync($"Camisetas/{id}");

            return respuesta.IsSuccessStatusCode;
        }

        public async Task<List<Categoria>> ObtenerCategoriasAsync()
        {
            var categorias = await _httpClient.GetFromJsonAsync<List<Categoria>>("Categorias");

            return categorias ?? new List<Categoria>();
        }
    }
}