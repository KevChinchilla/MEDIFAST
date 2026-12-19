namespace MediFast.API.Services;

// Tipos de notificación (deben coincidir con CK_Notificaciones_Tipo)
public static class TiposNotificacion
{
    public const string ConfirmacionCita = "ConfirmacionCita";
    public const string ReprogramacionCita = "ReprogramacionCita";
    public const string CancelacionCita = "CancelacionCita";
    public const string RecuperacionContrasena = "RecuperacionContrasena";
    public const string CambioContrasena = "CambioContrasena";
    public const string RecordatorioCita = "RecordatorioCita";
}
