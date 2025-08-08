namespace FondosApi.Core.Domain
{
    public class Fondo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal MontoMinimo { get; set; }
        public string Categoria { get; set; }
    }
}
