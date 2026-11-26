using RestApi.Entidades;

namespace RestApi.Datos;

public interface IReporteRepositorio
{
    Task<ReporteDiaDto> ObtenerReporteDiaAsync(DateOnly fecha);
}

