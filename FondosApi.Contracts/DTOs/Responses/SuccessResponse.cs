namespace FondosApi.Contracts.DTOs.Responses
{
    public record SuccessResponse<T>(
        T Data,
        string Message = "Operación exitosa",
        DateTime Fecha = default
    )
    {
        public SuccessResponse() : this(default!, "Operación exitosa", DateTime.UtcNow) { }
    };
}