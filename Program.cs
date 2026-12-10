using Calendario.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents();
builder.Services.AddSingleton<Cartas>();
var app = builder.Build();
app.Use(async (context, next) =>
{
    context.Response.Headers.CacheControl = "no-store";
    await next();
});
app.UseStaticFiles();
app.UseAntiforgery();
app.MapGet("/recuerdo/{dia:int}", (int dia, Cartas cartas) =>
{
    var ruta = cartas.FotoDisponible(dia);
    return ruta is null ? Results.NotFound() : Results.File(ruta, "image/jpeg");
});
app.MapGet("/audio/{dia:int}", (int dia, Cartas cartas) =>
{
    var ruta = cartas.AudioDisponible(dia);

    return ruta is null
        ? Results.NotFound()
        : Results.File(ruta, "audio/mp4", enableRangeProcessing: true);
});
app.MapRazorComponents<App>();
app.Run();
