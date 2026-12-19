using System.ComponentModel.DataAnnotations;
namespace MediFast.Web.Models;
public class PerfilViewModel
{
    public int UsuarioId { get; set; }
    [Required, StringLength(80, MinimumLength = 2), RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese su nombre usando solo letras.")] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(120, MinimumLength = 2), RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese sus apellidos usando solo letras.")] public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    [RegularExpression(@"^(\d{4}-?\d{4})?$", ErrorMessage = "Escriba un teléfono de 8 dígitos.")] public string? Telefono { get; set; }
    public string? TipoIdentificacion { get; set; }
    public string? Identificacion { get; set; }
    [DataType(DataType.Date)] public DateTime? FechaNacimiento { get; set; }
    [Display(Name = "Contacto de emergencia")] public string? ContactoEmergenciaNombre { get; set; }
    [RegularExpression(@"^(\d{4}-?\d{4})?$", ErrorMessage = "Escriba un teléfono de 8 dígitos.")] [Display(Name = "Teléfono de emergencia")] public string? ContactoEmergenciaTelefono { get; set; }
    [Display(Name = "Usar texto ampliado")] public bool PreferenciaTextoAmpliado { get; set; }
}
