using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TeamShirts_Razor.Interfaces;
using TeamShirts_Razor.Models;
using TeamShirts_Razor.Services;

namespace TeamShirts_Razor.Pages.Camisetas
{
    public class IndexModel : PageModel
    {

        private readonly IApiService _apiService;

        private readonly CarritoService _carritoService;


        public List<Camiseta> ListaCamisetas { get; set; } = new();



        public IndexModel(
            IApiService apiService,
            CarritoService carritoService)
        {
            _apiService = apiService;
            _carritoService = carritoService;
        }



        public async Task OnGetAsync(string? categoria)
        {

            ListaCamisetas = await _apiService.ObtenerCamisetasAsync();



            if (categoria == "nombre")
            {

                ListaCamisetas = ListaCamisetas
                    .Where(x => x.Equipo == "Madrid")
                    .ToList();

            }



            if (categoria == "sin-nombre")
            {

                ListaCamisetas = ListaCamisetas
                    .Where(x =>
                        x.Equipo == "Barcelona" ||
                        x.Equipo == "Manchester")
                    .ToList();

            }

        }



        public async Task<IActionResult> OnPostAgregarAsync(int id)
        {

            Camiseta? camiseta =
                await _apiService.ObtenerCamisetaPorIdAsync(id);



            if (camiseta != null)
            {

                _carritoService.Agregar(camiseta);

            }



            return RedirectToPage();

        }

    }
}