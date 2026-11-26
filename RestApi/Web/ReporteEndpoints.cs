using RestApi.Negocio;

namespace RestApi.Web;

public static class ReporteEndpoints
{
    public static void MapReporteEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/reportes")
            .RequireAuthorization("SoloAdmin");

        grupo.MapGet("/dia", (string? fecha, ReporteServicio s) =>
            Respuesta.Manejar(async () =>
            {
                var reporte = await s.ObtenerReporteDiaAsync(fecha);
                return Results.Ok(reporte);
            }));
    }
}

