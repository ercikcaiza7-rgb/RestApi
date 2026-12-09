using RestApi.Datos;
using RestApi.Entidades;

namespace RestApi.Negocio
{
    public class PedidoServicio(
        IPedidoRepositorio repo,
        IPlatoRepositorio platoRepo,
        IMesaRepositorio mesaRepo)
    {
        private static readonly string[] FlujoEstados =
            ["Pendiente", "Confirmado", "EnPreparacion", "Listo", "Entregado"];

        public async Task<PedidoActivoDto> CrearAsync(CrearPedidoRequest r)
        {
            if (r.MesaId <= 0)
                throw new ArgumentException("Debes seleccionar una mesa válida.");

            if (r.Items is null || r.Items.Count == 0)
                throw new ArgumentException("El pedido debe contener al menos un plato.");

            var mesa = await mesaRepo.ObtenerPorIdAsync(r.MesaId)
                ?? throw new KeyNotFoundException($"No existe la mesa {r.MesaId}.");

            var detalles = new List<DetallePedido>();

            foreach (var item in r.Items)
            {
                if (item.Cantidad <= 0)
                    throw new ArgumentException("La cantidad de cada plato debe ser mayor a 0.");

                var plato = await platoRepo.ObtenerPorIdAsync(item.PlatoId)
                    ?? throw new KeyNotFoundException($"No existe el plato {item.PlatoId}.");

                if (!plato.Disponible)
                    throw new InvalidOperationException($"El plato '{plato.Nombre}' no está disponible.");

                detalles.Add(new DetallePedido
                {
                    PlatoId = plato.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = plato.Precio
                });
            }

            var pedido = new Pedido
            {
                MesaId = mesa.Id,
                Fecha = DateTime.Now,
                Estado = "Pendiente",
                Detalles = detalles
            };

            await repo.AgregarAsync(pedido);

            return new PedidoActivoDto(
                Id: pedido.Id,
                Mesa: mesa.Numero,
                Estado: pedido.Estado,
                Total: detalles.Sum(d => d.Cantidad * d.PrecioUnitario)
            );
        }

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
