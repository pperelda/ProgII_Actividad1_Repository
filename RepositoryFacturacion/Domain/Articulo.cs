using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryFacturacion.Domain
{
    public class Articulo
    {
        public int Id { get; set; } // es IDENTITY en la DB
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public Articulo() { }   //Constructor sin parametros
        public Articulo(string nombre, decimal precio)
        {
            Nombre = nombre;
            Precio = precio;
        }

        public override string ToString()
        {
            return $" - {Nombre, -20} - ${Precio, -10}";
        }
    }
}
