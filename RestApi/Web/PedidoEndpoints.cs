using RestApi.Negocio;

namespace RestApi.Web
{
    public static class PedidoEndpoints
    {
        public static void MapPedidoEndpoints(this WebApplication app)
        {
            var grupo = app.MapGroup("/pedidos")
                           .RequireAuthorization("Personal");

            grupo.MapGet("/activos", (PedidoServicio s) =>
                Respuesta.Manejar(async () =>
                    Results.Ok(await s.ObtenerActivosAsync())));

            grupo.MapPatch("/{id:int}/avanzar", (int id, PedidoServicio s) =>
                Respuesta.Manejar(async () =>
                    Results.Ok(await s.AvanzarEstadoAsync(id))));
        }
    }
}
