namespace TeamShirts_Razor.Models
{
    public class ItemCarrito
    {
        public Camiseta Camiseta { get; set; } = new();

        public int Cantidad { get; set; } = 1;


        public decimal Subtotal
        {
            get
            {
                return Camiseta.Precio * Cantidad;
            }
        }
    }
}