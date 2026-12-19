using System.ComponentModel.DataAnnotations;

namespace MediFast.Web.Models;

public class RegistroViewModel
{
    [Required, StringLength(80, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese su nombre usando solo letras.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(120, MinimumLength = 2)]
    [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' -]+$", ErrorMessage = "Ingrese sus apellidos usando solo letras.")]
    [Display(Name = "Apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    [Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = string.Empty;

    [RegularExpression(@"^(\d{4}-?\d{4})?$", ErrorMessage = "Escriba un teléfono de 8 dígitos, por ejemplo 2222-3333.")]
    public string? Telefono { get; set; }

    [Required, Display(Name = "Tipo de identificación")]
    public string TipoIdentificacion { get; set; } = "Nacional";

    [Required, StringLength(20, MinimumLength = 6)]
    [Display(Name = "Identificación")]
    public string Identificacion { get; set; } = string.Empty;

    [DataType(DataType.Date), Display(Name = "Fecha de nacimiento")]
    public DateTime? FechaNacimiento { get; set; }

    [Required, StringLength(64, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,64}$", ErrorMessage = "Use al menos 8 caracteres con mayúscula, minúscula y número.")]
    [DataType(DataType.Password)]
    public string Contrasena { get; set; } = string.Empty;

    [Required, Compare(nameof(Contrasena), ErrorMessage = "Las contraseñas no coinciden.")]
    [DataType(DataType.Password), Display(Name = "Confirmar contraseña")]
    public string ConfirmarContrasena { get; set; } = string.Empty;
}

public class LoginViewModel
{
    [Required, EmailAddress, Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = string.Empty;
}

public class LoginResponseModel
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraUtc { get; set; }
    public int UsuarioId { get; set; }
    public int? PacienteId { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = [];
}

public class RecuperacionViewModel
{
    [Required, EmailAddress, Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = string.Empty;
}

public class RestablecerViewModel
{
    [Required]
    public string Token { get; set; } = string.Empty;
    [Required, StringLength(64, MinimumLength = 8), DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,64}$", ErrorMessage = "Use al menos 8 caracteres con mayúscula, minúscula y número.")]
    [Display(Name = "Nueva contraseña")]
    public string NuevaContrasena { get; set; } = string.Empty;
    [Required, Compare(nameof(NuevaContrasena), ErrorMessage = "Las contraseñas no coinciden."), DataType(DataType.Password)]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmarContrasena { get; set; } = string.Empty;
}

public class CambiarContrasenaViewModel
{
    [Required, DataType(DataType.Password), Display(Name = "Contraseña actual")]
    public string ContrasenaActual { get; set; } = string.Empty;
    [Required, StringLength(64, MinimumLength = 8), DataType(DataType.Password)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,64}$", ErrorMessage = "Use al menos 8 caracteres con mayúscula, minúscula y número.")]
    [Display(Name = "Nueva contraseña")]
    public string NuevaContrasena { get; set; } = string.Empty;
    [Required, Compare(nameof(NuevaContrasena), ErrorMessage = "Las contraseñas no coinciden."), DataType(DataType.Password)]
    [Display(Name = "Confirmar nueva contraseña")]
    public string ConfirmarContrasena { get; set; } = string.Empty;
}
