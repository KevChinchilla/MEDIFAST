using System.ComponentModel.DataAnnotations;

namespace MediFast.API.DTOs;

public class PerfilUsuarioDto
{
    public int UsuarioId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? TipoIdentificacion { get; set; }
    public string? Identificacion { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string? ContactoEmergenciaNombre { get; set; }
    public string? ContactoEmergenciaTelefono { get; set; }
    public bool PreferenciaTextoAmpliado { get; set; }
}

public class ActualizarPerfilRequest
{
    [Required, StringLength(80, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese su nombre usando solo letras.")]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(120, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese sus apellidos usando solo letras.")]
    public string Apellidos { get; set; } = string.Empty;

    [RegularExpression(@"^(\d{4}-?\d{4})?$", ErrorMessage = "Escriba un teléfono de 8 dígitos, por ejemplo 2222-3333.")]
    public string? Telefono { get; set; }

    [StringLength(100)]
    public string? ContactoEmergenciaNombre { get; set; }

    [RegularExpression(@"^(\d{4}-?\d{4})?$", ErrorMessage = "Escriba un teléfono de 8 dígitos.")]
    public string? ContactoEmergenciaTelefono { get; set; }

    public bool PreferenciaTextoAmpliado { get; set; }
}
