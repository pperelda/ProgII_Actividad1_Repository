namespace RepositoryFacturacion.Domain
{
    public class FormaPago
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public FormaPago() { }      //Constructor sin parametros
        public override string ToString()
        {
            return Nombre;
        }
    }
}