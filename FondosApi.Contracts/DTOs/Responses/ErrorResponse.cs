namespace FondosApi.Contracts.DTOs.Responses
{
    public record ErrorResponse(
        string Error,
        string? Detalle = null,
        DateTime Fecha = default
    )
    {
        public ErrorResponse() : this("", null, DateTime.UtcNow) { }
    };
}