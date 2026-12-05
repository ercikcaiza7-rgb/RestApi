using RestApi.Datos;
using RestApi.Entidades;

namespace RestApi.Negocio
{
    public class PedidoServicio(IPedidoRepositorio repo)
    {
        private static readonly string[] FlujoEstados =
            ["Pendiente", "Confirmado", "EnPreparacion", "Listo", "Entregado"];

        public async Task<List<PedidoActivoDto>> ObtenerActivosAsync()
        {
            var pedidos = await repo.ObtenerActivosAsync();

            return pedidos.Select(p => new PedidoActivoDto(
                Id: p.Id,
                Mesa: p.Mesa?.Numero ?? p.MesaId,
                Estado: p.Estado,
                Total: p.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario)
            )).ToList();
        }

        public async Task<PedidoActivoDto> AvanzarEstadoAsync(int id)
        {
            var pedido = await repo.ObtenerPorIdAsync(id)
                ?? throw new KeyNotFoundException($"No existe el pedido {id}");

            var indiceActual = Array.IndexOf(FlujoEstados, pedido.Estado);

            if (indiceActual == -1)
                throw new InvalidOperationException($"Estado actual inválido: {pedido.Estado}");

            if (indiceActual >= FlujoEstados.Length - 1)
                throw new InvalidOperationException("El pedido ya fue entregado y no puede avanzar más.");

            pedido.Estado = FlujoEstados[indiceActual + 1];
            await repo.GuardarCambiosAsync();

            return new PedidoActivoDto(
                Id: pedido.Id,
                Mesa: pedido.Mesa?.Numero ?? pedido.MesaId,
                Estado: pedido.Estado,
                Total: pedido.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario)
            );
        }
    }
}
