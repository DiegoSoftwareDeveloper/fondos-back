using Amazon.SimpleEmail;
using Amazon.SimpleNotificationService;
using FondosApi.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace FondosApi.Infrastructure.Services
{
    public class AwsNotificacionService : INotificacionService
    {
        private readonly IAmazonSimpleEmailService _sesClient;
        private readonly IAmazonSimpleNotificationService _snsClient;
        private readonly ILogger<AwsNotificacionService> _logger;

        public AwsNotificacionService(
            IAmazonSimpleEmailService sesClient,
            IAmazonSimpleNotificationService snsClient,
            ILogger<AwsNotificacionService> logger)
        {
            _sesClient = sesClient;
            _snsClient = snsClient;
            _logger = logger;
        }

        public async Task Enviar(string mensaje, string canal)
        {
            try
            {
                var resultado = canal.ToLower() switch
                {
                    "email" => await EnviarEmailAsync(mensaje),
                    "sms" => await EnviarSmsAsync(mensaje),
                    _ => throw new ArgumentException($"Canal no soportado: {canal}")
                };

                if (!resultado)
                {
                    _logger.LogError("Fallo al enviar por {canal}", canal);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enviando notificación por {canal}. Mensaje: {mensaje}",
                    canal, mensaje);
                throw;
            }
        }

        private async Task<bool> EnviarEmailAsync(string mensaje)
        {
            // Implementación real con AWS SES
            var response = await _sesClient.SendEmailAsync(new()
            {
                Destination = new() { ToAddresses = { "cliente@example.com" } },
                Message = new()
                {
                    Subject = new("Notificación de Fondo"),
                    Body = new() { Text = new(mensaje) }
                },
                Source = "notificaciones@fondosapi.com"
            });

            return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
        }

        private async Task<bool> EnviarSmsAsync(string mensaje)
        {
            // Implementación real con AWS SNS
            var response = await _snsClient.PublishAsync(new()
            {
                Message = mensaje,
                PhoneNumber = "+573001234567" // Número de ejemplo
            });

            return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
        }
    }
}