using Microsoft.AspNetCore.Mvc.RazorPages;
using TeamShirts_Razor.Interfaces;
using TeamShirts_Razor.Models;

namespace TeamShirts_Razor.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IApiService _apiService;

        public string Titulo { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public List<Camiseta> ListaCamisetas { get; set; } = new();

        public IndexModel(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task OnGetAsync()
        {
            Titulo = "Team Shirts";

            Descripcion =
                "Encuentra camisetas de fútbol de tus equipos favoritos con diseños únicos y calidad premium.";

            ListaCamisetas = await _apiService.ObtenerCamisetasAsync();
        }
    }
}