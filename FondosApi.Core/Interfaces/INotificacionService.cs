namespace FondosApi.Core.Interfaces
{
    public interface INotificacionService
    {
        Task Enviar(string mensaje, string canal);
    }
}
