using System.ComponentModel.DataAnnotations;

namespace FondosApi.Contracts.DTOs
{
    public record SuscripcionDto(
        [Required(ErrorMessage = "El ID del fondo es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "ID de fondo inválido")]
        int FondoId,

        [Required(ErrorMessage = "El canal es obligatorio")]
        [RegularExpression("email|sms", ErrorMessage = "Canal debe ser 'email' o 'sms'")]
        string CanalNotificacion
    );
}
