using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TeamShirts_Razor.Interfaces;
using TeamShirts_Razor.Models;

namespace TeamShirts_Razor.Pages.Admin
{
    public class IndexModel : PageModel
    {

        private readonly IApiService _apiService;


        public List<Camiseta> Camisetas { get; set; } = new();



        [BindProperty]
        public Camiseta NuevaCamiseta { get; set; } = new();



        [BindProperty]
        public Camiseta EditarCamiseta { get; set; } = new();



        public bool MostrarFormulario { get; set; }

        public bool ModoEditar { get; set; }



        public IndexModel(IApiService apiService)
        {
            _apiService = apiService;
        }



        public async Task OnGetAsync()
        {
            Camisetas = await _apiService.ObtenerCamisetasAsync();
        }




        public async Task<IActionResult> OnPostMostrarAgregarAsync()
        {

            Camisetas = await _apiService.ObtenerCamisetasAsync();

            MostrarFormulario = true;

            ModoEditar = false;


            return Page();

        }




        public async Task<IActionResult> OnPostAgregarAsync()
        {

            if (!ModelState.IsValid)
            {

                Camisetas = await _apiService.ObtenerCamisetasAsync();

                MostrarFormulario = true;

                ModoEditar = false;

                return Page();

            }



            await _apiService.CrearCamisetaAsync(NuevaCamiseta);


            return RedirectToPage();

        }




        public async Task<IActionResult> OnPostEliminarAsync(int id)
        {

            await _apiService.EliminarCamisetaAsync(id);


            return RedirectToPage();

        }




        public async Task<IActionResult> OnPostEditarAsync(int id)
        {

            Camiseta? camiseta =
                await _apiService.ObtenerCamisetaPorIdAsync(id);



            if (camiseta != null)
            {

                EditarCamiseta = camiseta;

                MostrarFormulario = true;

                ModoEditar = true;

            }



            Camisetas = await _apiService.ObtenerCamisetasAsync();


            return Page();

        }




        public async Task<IActionResult> OnPostActualizarAsync()
        {

            if (!ModelState.IsValid)
            {

                Camisetas = await _apiService.ObtenerCamisetasAsync();

                MostrarFormulario = true;

                ModoEditar = true;

                return Page();

            }



            await _apiService.ActualizarCamisetaAsync(EditarCamiseta);



            return RedirectToPage();

        }

    }
}