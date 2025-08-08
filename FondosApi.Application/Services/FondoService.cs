using FondosApi.Application.Interfaces;
using FondosApi.Contracts.DTOs;
using FondosApi.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace FondosApi.Application.Services
{
    public class FondoService : IFondoService
    {
        private readonly IFondoRepository _repo;
        private readonly INotificacionService _notificacion;
        private readonly ILogger<FondoService> _logger;

        public FondoService(IFondoRepository repo, INotificacionService notificacion, ILogger<FondoService> logger)
        {
            _repo = repo;
            _notificacion = notificacion;
            _logger = logger;
        }

        public async Task SuscribirFondo(int fondoId, string canalNotificacion)
        {
            var fondo = await _repo.ObtenerPorIdAsync(fondoId);
            var saldo = await _repo.ObtenerSaldoAsync();

            if (saldo < fondo.MontoMinimo)
            {
                _logger.LogWarning(
                        "Saldo insuficiente para suscripción. Fondo: {FondoNombre} (ID: {FondoId}), " +
                        "Mínimo requerido: {MontoMinimo}, Saldo actual: {Saldo}",
                        fondo.Nombre, fondoId, fondo.MontoMinimo, saldo);

                throw new InvalidOperationException(
                        $"No tiene saldo disponible para vincularse al fondo {fondo.Nombre}. " +
                        $"Monto mínimo requerido: {fondo.MontoMinimo:C}, Saldo actual: {saldo:C}"
                    );
            }

            await _repo.RegistrarTransaccionAsync(fondoId, "APERTURA");
            await _notificacion.Enviar(
                mensaje: $"¡Suscripción exitosa! Te has unido al fondo {fondo.Nombre}.",
                canal: canalNotificacion
            );
        }

        public async Task CancelarFondo(int fondoId, string canalNotificacion)
        {
            var fondo = await _repo.ObtenerPorIdAsync(fondoId);

            _logger.LogDebug("Fondo a cancelar: {FondoNombre}", fondo.Nombre);

            await _repo.RegistrarTransaccionAsync(fondoId, "CANCELACION");

            await _notificacion.Enviar(
                mensaje: $"Has cancelado tu participación en el fondo {fondo.Nombre}. " +
                         $"El monto de vinculación ha sido reintegrado a tu saldo.",
                canal: canalNotificacion
            );

            _logger.LogInformation("Cancelación completada exitosamente");
        }

        public async Task<IEnumerable<TransaccionDto>> ObtenerHistorial(
            int limit = 50,
            string? lastKey = null,
            DateTime? startDate = null,
            DateTime? endDate = null
        )
        {
            var (transacciones, _) = await _repo.ObtenerHistorialTransaccionesAsync(
                limit,
                lastKey,
                startDate,
                endDate);

            _logger.LogDebug("Se obtuvieron {Count} transacciones", transacciones.Count());

            var dtos = new List<TransaccionDto>();
            foreach (var t in transacciones)
            {
                dtos.Add(new TransaccionDto(
                    t.Id,
                    t.Fecha,
                    t.FondoId,
                    t.Tipo,
                    await _repo.ObtenerNombreFondoAsync(t.FondoId),
                    await _repo.ObtenerMontoMinimoAsync(t.FondoId)
                ));
            }

            return dtos;
        }
    }
}
