public sealed class Cartas(IWebHostEnvironment entorno, IConfiguration configuracion)
{
    private static readonly TimeZoneInfo Madrid = TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid");
    public DateOnly Hoy
    {
        get
        {

            if (entorno.IsDevelopment() && DateOnly.TryParseExact(configuracion["FechaDePrueba"], "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var prueba))
                return prueba;
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Madrid));
        }
    }
    public bool Disponible(int dia) => dia is >= 1 and <= 24 && Hoy >= new DateOnly(2026, 12, dia);
    private string Archivo(int dia, string extension) =>
        Path.Combine(entorno.ContentRootPath, "Privado", $"dia-{dia:00}.{extension}");

    public string? FotoDisponible(int dia) =>
        Disponible(dia) && File.Exists(Archivo(dia, "jpg")) ? Archivo(dia, "jpg") : null;

    public string? AudioDisponible(int dia)
    {
        if (!Disponible(dia))
            return null;

        var ruta = Archivo(dia, "m4a");
        return File.Exists(ruta) ? ruta : null;
    }

    public string? Mensaje(int dia) => Disponible(dia) ? File.ReadAllText(Archivo(dia, "txt")) : null;
    public bool TienePrevia(int dia) =>
        File.Exists(Path.Combine(entorno.WebRootPath, "previas", $"dia-{dia:00}.jpg"));
    public bool TienePortada(int dia) =>
        File.Exists(Path.Combine(entorno.WebRootPath, "portadas", $"dia-{dia:00}.jpg"));
}
