using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RepositoryFacturacion.Domain
{
    public class Factura
    {
        public int NroFactura { get; set; } // PK de tabla T_FACTURAS en BD
        public DateOnly Fecha { get; set; }
        public FormaPago FormaPago { get; set; }
        public string Cliente { get; set; }
        public List<DetalleFactura> Detalle { get; set; }
        public Factura() { }    //Constructor sin parametros
        public override string ToString()
        {
            return $"Nro Factura: {NroFactura} \n" +
                $"Fecha: {Fecha} \n" +
                $"Cliente: {Cliente} \n" +
                $"Forma Pago: {FormaPago.Nombre}";
        }

    }
}
