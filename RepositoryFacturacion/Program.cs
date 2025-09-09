using RepositoryFacturacion.Data;
using RepositoryFacturacion.Domain;

IArticuloRepository repository = new ArticuloRepositoryADO();
List<Articulo> lst = repository.GetAll();

if(lst.Count == 0)
{
    Console.WriteLine("No existen registros en la base de datos");
}
else
{
    foreach (Articulo x in lst)
    {
        Console.WriteLine(x.ToString());
    }
}

/*
var oArtriculo = new Articulo("Pincel de 2 pulgadas", (decimal)890.50);
if (repository.Save(oArtriculo))
{
    Console.WriteLine("El articulo se cargo correctamente a la base de datos");
}
else 
{
    Console.WriteLine("No se pudo cargar el articulo");
}
*/