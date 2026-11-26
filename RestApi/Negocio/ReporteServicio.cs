using System.Globalization;
using RestApi.Datos;
using RestApi.Entidades;

namespace RestApi.Negocio;

public class ReporteServicio(IReporteRepositorio repo)
{
    public async Task<ReporteDiaDto> ObtenerReporteDiaAsync(string? fechaTexto)
    {
        DateOnly fechaConsulta;

        if (string.IsNullOrWhiteSpace(fechaTexto))
        {
            fechaConsulta = DateOnly.FromDateTime(DateTime.Today);
        }
        else if (!DateOnly.TryParseExact(
            fechaTexto.Trim(),
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out fechaConsulta))
        {
            // Respuesta.Manejar atrapa ArgumentException y devuelve HTTP 400
            throw new ArgumentException("El formato de fecha debe ser AAAA-MM-DD (ejemplo: 2026-11-26).");
        }

        return await repo.ObtenerReporteDiaAsync(fechaConsulta);
    }
}
