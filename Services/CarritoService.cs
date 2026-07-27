using System.Text.Json;
using Microsoft.AspNetCore.Http;
using TeamShirts_Razor.Models;

namespace TeamShirts_Razor.Services
{
    public class CarritoService
    {
        private const string SessionKey = "Carrito";

        private readonly IHttpContextAccessor _httpContextAccessor;

        public CarritoService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session =>
            _httpContextAccessor.HttpContext!.Session;

        private List<ItemCarrito> ObtenerCarrito()
        {
            string? datos = Session.GetString(SessionKey);

            if (string.IsNullOrEmpty(datos))
            {
                return new List<ItemCarrito>();
            }

            return JsonSerializer.Deserialize<List<ItemCarrito>>(datos)
                   ?? new List<ItemCarrito>();
        }

        private void GuardarCarrito(List<ItemCarrito> carrito)
        {
            string datos = JsonSerializer.Serialize(carrito);

            Session.SetString(SessionKey, datos);
        }

        public List<ItemCarrito> ObtenerItems()
        {
            return ObtenerCarrito();
        }

        public void Agregar(Camiseta camiseta)
        {
            var carrito = ObtenerCarrito();

            var item = carrito.FirstOrDefault(x => x.Camiseta.Id == camiseta.Id);

            if (item != null)
            {
                item.Cantidad++;
            }
            else
            {
                carrito.Add(new ItemCarrito
                {
                    Camiseta = camiseta,
                    Cantidad = 1
                });
            }

            GuardarCarrito(carrito);
        }

        public void AumentarCantidad(int id)
        {
            var carrito = ObtenerCarrito();

            var item = carrito.FirstOrDefault(x => x.Camiseta.Id == id);

            if (item != null)
            {
                item.Cantidad++;

                GuardarCarrito(carrito);
            }
        }

        public void DisminuirCantidad(int id)
        {
            var carrito = ObtenerCarrito();

            var item = carrito.FirstOrDefault(x => x.Camiseta.Id == id);

            if (item != null)
            {
                item.Cantidad--;

                if (item.Cantidad <= 0)
                {
                    carrito.Remove(item);
                }

                GuardarCarrito(carrito);
            }
        }

        public void Eliminar(int id)
        {
            var carrito = ObtenerCarrito();

            var item = carrito.FirstOrDefault(x => x.Camiseta.Id == id);

            if (item != null)
            {
                carrito.Remove(item);

                GuardarCarrito(carrito);
            }
        }

        public void Vaciar()
        {
            Session.Remove(SessionKey);
        }

        public decimal ObtenerTotal()
        {
            return ObtenerCarrito().Sum(x => x.Subtotal);
        }

        public int ObtenerCantidadProductos()
        {
            return ObtenerCarrito().Sum(x => x.Cantidad);
        }
    }
}