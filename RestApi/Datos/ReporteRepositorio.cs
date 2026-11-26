using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;

namespace RestApi.Datos;

public class ReporteRepositorio(RestauranteContext db) : IReporteRepositorio
{
    public async Task<ReporteDiaDto> ObtenerReporteDiaAsync(DateOnly fecha)
    {
        // Rango exacto: desde las 00:00 del día hasta antes de las 00:00 del día siguiente
        var inicio = fecha.ToDateTime(TimeOnly.MinValue);
        var fin = inicio.AddDays(1);

        var pedidosDelDia = db.Pedidos
            .AsNoTracking()
            .Where(p => p.Fecha >= inicio && p.Fecha < fin);

        // 1. Cantidad de pedidos por estado con GROUP BY en SQL
        var porEstadoRaw = await pedidosDelDia
            .GroupBy(p => p.Estado)
            .Select(g => new
            {
                Estado = g.Key,
                Cantidad = g.Count()
            })
            .ToListAsync();

        var porEstado = porEstadoRaw
            .Select(x => new EstadoConteoDto(x.Estado, x.Cantidad))
            .ToList();

        var totalPedidos = porEstado.Sum(e => e.Cantidad);

        // 2. Total vendido y ticket promedio de pedidos Entregado o Pagado (con GROUP BY en SQL)
        var estadosFacturados = new[] { "Entregado", "Pagado" };

        var totalesPorPedido = await db.Detalles
            .AsNoTracking()
            .Join(
                pedidosDelDia.Where(p => estadosFacturados.Contains(p.Estado)),
                d => d.PedidoId,
                p => p.Id,
                (d, p) => new { p.Id, Subtotal = d.Cantidad * d.PrecioUnitario }
            )
            .GroupBy(x => x.Id)
            .Select(g => g.Sum(x => x.Subtotal))
            .ToListAsync();

        var totalVendido = totalesPorPedido.Sum();
        var ticketPromedio = totalesPorPedido.Count > 0
            ? Math.Round(totalesPorPedido.Average(), 2)
            : 0m;

        // 3. Top 5 platos más vendidos del día agrupando detalles por plato en SQL
        var topPlatosRaw = await db.Detalles
            .AsNoTracking()
            .Join(
                pedidosDelDia.Where(p => p.Estado != "Cancelado"),
                d => d.PedidoId,
                p => p.Id,
                (d, p) => d
            )
            .Join(
                db.Platos.IgnoreQueryFilters(),
                d => d.PlatoId,
                pl => pl.Id,
                (d, pl) => new { pl.Id, pl.Nombre, d.Cantidad, d.PrecioUnitario }
            )
            .GroupBy(x => new { x.Id, x.Nombre })
            .Select(g => new
            {
                Plato = g.Key.Nombre,
                Cantidad = g.Sum(x => x.Cantidad),
                Total = g.Sum(x => x.Cantidad * x.PrecioUnitario)
            })
            .OrderByDescending(x => x.Cantidad)
            .ThenByDescending(x => x.Total)
            .Take(5)
            .ToListAsync();

        var topPlatos = topPlatosRaw
            .Select(x => new PlatoVendidoDto(x.Plato, x.Cantidad, x.Total))
            .ToList();

        return new ReporteDiaDto(
            Fecha: fecha,
            TotalPedidos: totalPedidos,
            TotalVendido: totalVendido,
            TicketPromedio: ticketPromedio,
            TopPlatos: topPlatos,
            PorEstado: porEstado
        );
    }
}
