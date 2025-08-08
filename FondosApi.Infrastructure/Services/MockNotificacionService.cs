using FondosApi.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace FondosApi.Infrastructure.Services
{
    public class MockNotificacionService : INotificacionService
    {
        private readonly ILogger<MockNotificacionService> _logger;

        public MockNotificacionService(ILogger<MockNotificacionService> logger)
        {
            _logger = logger;
        }

        public Task Enviar(string mensaje, string canal)
        {
            _logger.LogInformation(
                "MOCK: Simulando envío por {canal}. Mensaje: {mensaje}",
                canal, mensaje);

            return Task.FromResult(true); // Siempre retorna éxito en desarrollo
        }
    }
}