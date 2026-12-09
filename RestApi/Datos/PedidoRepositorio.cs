using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;

namespace RestApi.Datos
{
    public class PedidoRepositorio(RestauranteContext db) : IPedidoRepositorio
    {
        public Task<List<Pedido>> ObtenerActivosAsync() =>
            db.Pedidos
              .AsNoTracking()
              .Include(p => p.Mesa)
              .Include(p => p.Detalles)
              .Where(p => p.Estado != "Entregado")
              .OrderBy(p => p.Fecha)
              .ToListAsync();

        public Task<Pedido?> ObtenerPorIdAsync(int id) =>
            db.Pedidos
              .Include(p => p.Mesa)
              .Include(p => p.Detalles)
              .FirstOrDefaultAsync(p => p.Id == id);

        public async Task AgregarAsync(Pedido pedido)
        {
            await db.Pedidos.AddAsync(pedido);
            await db.SaveChangesAsync();
        }

        public Task GuardarCambiosAsync() =>
            db.SaveChangesAsync();
    }
}
