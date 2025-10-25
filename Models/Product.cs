using System;

namespace G15_InventoryApp_Modern.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string G15_nombre { get; set; }
        public string G15_categoria { get; set; }
        public decimal G15_precio { get; set; }
        public int G15_cantidad { get; set; }

        public decimal G15_valorTotal => G15_precio * G15_cantidad;
    }
}
