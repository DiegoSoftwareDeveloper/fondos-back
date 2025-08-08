using FondosApi.Application.Services;
using FondosApi.Core.Domain;
using FondosApi.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace FondosApi.Tests.Services
{
    public class FondoServiceTests
    {
        private readonly Mock<IFondoRepository> _mockRepo;
        private readonly Mock<INotificacionService> _mockNotificacion;
        private readonly Mock<ILogger<FondoService>> _mockLogger;
        private readonly FondoService _service;

        public FondoServiceTests()
        {
            _mockRepo = new Mock<IFondoRepository>();
            _mockNotificacion = new Mock<INotificacionService>();
            _mockLogger = new Mock<ILogger<FondoService>>();
            _service = new FondoService(_mockRepo.Object, _mockNotificacion.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task SuscribirFondo_SaldoInsuficiente_DevuelveError()
        {
            // Arrange
            _mockRepo.Setup(r => r.ObtenerSaldoAsync()).ReturnsAsync(10000m);
            _mockRepo.Setup(r => r.ObtenerPorIdAsync(1)).ReturnsAsync(new Fondo
            {
                Id = 1,
                Nombre = "Fondo Premium",
                MontoMinimo = 500000m,
                Categoria = "FPV"
            });

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.SuscribirFondo(1, "email")
            );

            // Verify
            _mockNotificacion.Verify(
                x => x.Enviar(It.IsAny<string>(), It.IsAny<string>()),
                Times.Never);
        }
    }
}