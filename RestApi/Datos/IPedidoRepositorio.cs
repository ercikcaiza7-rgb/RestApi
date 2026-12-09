using RestApi.Entidades;

namespace RestApi.Datos
{
    public interface IPedidoRepositorio
    {
        Task<List<Pedido>> ObtenerActivosAsync();
        Task<Pedido?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Pedido pedido);
        Task GuardarCambiosAsync();
    }
}
