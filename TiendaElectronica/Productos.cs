using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaElectronica
{
    public class Productos
    {
        public string StockID { get; set; }
        public string ConfigID { get; set; }
        public string Nombre { get; set; }
        public string Caracteristicas { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Proveedor { get; set; }
    }
}
