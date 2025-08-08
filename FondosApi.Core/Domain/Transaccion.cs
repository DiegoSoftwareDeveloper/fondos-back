namespace FondosApi.Core.Domain
{
    public class Transaccion
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public int FondoId { get; set; }
        public string Tipo { get; set; } // "APERTURA" o "CANCELACION"
    }
}
