using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TeamShirts_Razor.Models;
using TeamShirts_Razor.Services;

namespace TeamShirts_Razor.Pages.Carrito
{
    public class IndexModel : PageModel
    {
        private readonly CarritoService _carritoService;

        public List<ItemCarrito> Items { get; set; } = new();

        public decimal Total { get; set; }

        public IndexModel(CarritoService carritoService)
        {
            _carritoService = carritoService;
        }

        public void OnGet()
        {
            Items = _carritoService.ObtenerItems();

            Total = _carritoService.ObtenerTotal();
        }

        public IActionResult OnPostAumentar(int id)
        {
            _carritoService.AumentarCantidad(id);

            return RedirectToPage();
        }

        public IActionResult OnPostDisminuir(int id)
        {
            _carritoService.DisminuirCantidad(id);

            return RedirectToPage();
        }

        public IActionResult OnPostVaciar()
        {
            _carritoService.Vaciar();

            return RedirectToPage();
        }
    }
}