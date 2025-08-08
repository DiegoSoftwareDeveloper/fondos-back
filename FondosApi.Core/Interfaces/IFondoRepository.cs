using FondosApi.Core.Domain;

namespace FondosApi.Core.Interfaces
{
    public interface IFondoRepository
    {
        Task<Fondo> ObtenerPorIdAsync(int fondoId);
        Task<decimal> ObtenerSaldoAsync();
        Task RegistrarTransaccionAsync(int fondoId, string tipoTransaccion);
        Task<(IEnumerable<Transaccion>, string?)> ObtenerHistorialTransaccionesAsync(
        int limit = 50,
        string? lastEvaluatedKey = null,
        DateTime? startDate = null,
        DateTime? endDate = null);
        Task<string> ObtenerNombreFondoAsync(int fondoId);
        Task<decimal> ObtenerMontoMinimoAsync(int fondoId);
        Task<Dictionary<int, (string nombre, decimal monto)>> ObtenerDatosFondosBatchAsync(IEnumerable<int> fondosIds);
    }
}
