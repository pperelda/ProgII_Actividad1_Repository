using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryFacturacion.Domain
{
    public class DetalleFactura
    {
        public int Id { get; set; }
        public Articulo Articulo { get; set; }
        public int Cantidad { get; set; }
        public DetalleFactura() { }     //Constructor sin parametros
        public override string ToString()
        {
            return $"Detalle nro: {Id} \n" +
                $"Articulo: {Articulo.Nombre} \n" +
                $"Cantidad: {Cantidad}";
        }
    }
}
