using System.ComponentModel.DataAnnotations;

namespace MediFast.API.DTOs;

public class RegistroUsuarioRequest
{
    [Required, StringLength(80, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese su nombre usando solo letras.")]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(120, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese sus apellidos usando solo letras.")]
    public string Apellidos { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Correo { get; set; } = string.Empty;

    [RegularExpression(@"^(\d{4}-?\d{4})?$", ErrorMessage = "Escriba un teléfono de 8 dígitos, por ejemplo 2222-3333.")]
    public string? Telefono { get; set; }

    [Required]
    public string TipoIdentificacion { get; set; } = "Nacional";

    [Required, StringLength(20, MinimumLength = 6)]
    public string Identificacion { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime? FechaNacimiento { get; set; }

    [Required, StringLength(64, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,64}$", ErrorMessage = "Use al menos 8 caracteres con mayúscula, minúscula y número.")]
    public string Contrasena { get; set; } = string.Empty;

    [Required, Compare(nameof(Contrasena), ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarContrasena { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required, EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public string Contrasena { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraUtc { get; set; }
    public int UsuarioId { get; set; }
    public int? PacienteId { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = [];
}

public class RecuperacionRequest
{
    [Required, EmailAddress]
    public string Correo { get; set; } = string.Empty;
}

public class RestablecimientoRequest
{
    [Required]
    public string Token { get; set; } = string.Empty;

    [Required, StringLength(64, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,64}$", ErrorMessage = "Use al menos 8 caracteres con mayúscula, minúscula y número.")]
    public string NuevaContrasena { get; set; } = string.Empty;

    [Required, Compare(nameof(NuevaContrasena), ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarContrasena { get; set; } = string.Empty;
}

public class CambiarContrasenaRequest
{
    [Required]
    public string ContrasenaActual { get; set; } = string.Empty;

    [Required, StringLength(64, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,64}$", ErrorMessage = "Use al menos 8 caracteres con mayúscula, minúscula y número.")]
    public string NuevaContrasena { get; set; } = string.Empty;

    [Required, Compare(nameof(NuevaContrasena), ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarContrasena { get; set; } = string.Empty;
}
