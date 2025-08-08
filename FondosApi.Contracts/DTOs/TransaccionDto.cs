namespace FondosApi.Contracts.DTOs
{
    public record TransaccionDto(
        string Id,
        DateTime Fecha,
        int FondoId,
        string Tipo,  // "APERTURA" o "CANCELACION"
        string NombreFondo,      // Opcional: Para evitar joins en frontend
        decimal MontoMinimo      // Opcional: Para mostrar detalles
    );
}