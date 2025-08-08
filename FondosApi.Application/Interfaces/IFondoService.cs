using FondosApi.Contracts.DTOs;

namespace FondosApi.Application.Interfaces
{
    public interface IFondoService
    {
        Task SuscribirFondo(int fondoId, string canalNotificacion);
        Task CancelarFondo(int fondoId, string canalNotificacion);
        Task<IEnumerable<TransaccionDto>> ObtenerHistorial(
        int limit = 50,
        string? lastKey = null,
        DateTime? startDate = null,
        DateTime? endDate = null);
    }
}
