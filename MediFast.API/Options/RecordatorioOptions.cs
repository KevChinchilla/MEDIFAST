namespace MediFast.API.Options;

public class RecordatorioOptions
{
    public const string Seccion = "Recordatorios";

    public bool Habilitado { get; set; } = true;

    public int HorasAntes { get; set; } = 24;

    public int IntervaloMinutos { get; set; } = 30;
}
