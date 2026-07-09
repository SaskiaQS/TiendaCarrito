namespace TiendaCarrito.Models
{
    public class CarritoItem
    {
        public int Id { get; set; }

        public int ProductoId { get; set; }

        public string NombreProducto { get; set; } = "";

        public decimal Precio { get; set; }

        public int Cantidad { get; set; }

        public decimal Subtotal
        {
            get
            {
                return Precio * Cantidad;
            }
        }
    }
}