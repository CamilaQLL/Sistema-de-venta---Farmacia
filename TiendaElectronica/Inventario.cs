using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiendaElectronica
{
    public static class Inventario
    {
        public static List<Productos> Productos = new List<Productos>
        {
            new Productos { StockID = "028", ConfigID = "G92", Nombre = "Paquete Lapicero", Caracteristicas = "12 unidades, colores negro, rojo y azul", Categoria = "Libreria", Precio = 10m, Stock = 40, Proveedor = "FaberCastell" },
            new Productos { StockID = "362", ConfigID = "F32", Nombre = "Paquete Liquipaper", Caracteristicas = "9 unidades, unidad 120 ml", Categoria = "Libreria", Precio = 15m, Stock = 50, Proveedor = "Artesco" },
            new Productos { StockID = "101", ConfigID = "A01", Nombre = "Cuderno Cuadriculado", Caracteristicas = "De 100 páginas, hojas blancas", Categoria = "Libreria", Precio = 5.50m, Stock = 100, Proveedor = "Lorito" },
            new Productos { StockID = "012", ConfigID = "Z29", Nombre = "Azucar Morena 1K", Caracteristicas = "Bolsa de azucar morena", Categoria = "Abarrotes", Precio = 3.60m, Stock = 55, Proveedor = "Moreno" },
            new Productos { StockID = "203", ConfigID = "B33", Nombre = "Aceite Oliva 500ml", Caracteristicas = "Aceite extra virgen 500ml", Categoria = "Abarrotes", Precio = 5.00m, Stock = 80, Proveedor = "Oliva" },
            new Productos { StockID = "044", ConfigID = "A04", Nombre = "Leche en tarro x6", Caracteristicas = "Paquete de 6 tarros leche gloria", Categoria = "Abarrotes", Precio = 23.40m, Stock = 70, Proveedor = "Gloria" },
            new Productos { StockID = "394", ConfigID = "P26", Nombre = "Galon de agua", Caracteristicas = "Galon de 8L, Marca Cielo", Categoria = "Abarrotes", Precio = 5m, Stock = 30, Proveedor = "Cielo" },
            new Productos { StockID = "173", ConfigID = "A40", Nombre = "Arroz Costeña 1K", Caracteristicas = "Arroz blanco empacado", Categoria = "Abarrotes", Precio = 4.5m, Stock = 120, Proveedor = "Costeño" },
            new Productos { StockID = "142", ConfigID = "P31", Nombre = "Mazamorra morada paquete", Caracteristicas = "Polvo para preparar mazamorra morada", Categoria = "Abarrotes", Precio = 4.2m, Stock = 30, Proveedor = "Negrita" }
        };
    }
}
