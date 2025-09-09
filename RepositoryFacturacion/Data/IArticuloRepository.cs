using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryFacturacion.Domain;

namespace RepositoryFacturacion.Data
{
    public interface IArticuloRepository
    {
        public List<Articulo> GetAll(); // Consultar todos los registros existentes
        public Articulo GetById(int id);    // Consultar un solo registro
        public bool Save(Articulo oArticulo);    // Guardar/editar un registro
        public bool Delete(int Id); //Eliminar un registro

    }
}
