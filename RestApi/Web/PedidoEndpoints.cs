using RestApi.Entidades;
using RestApi.Negocio;

namespace RestApi.Web
{
    public static class PedidoEndpoints
    {
        public static void MapPedidoEndpoints(this WebApplication app)
        {
            var grupo = app.MapGroup("/pedidos");

            // Crear pedido: requiere cualquier usuario logueado (Cliente, Mesero, Admin)
            grupo.MapPost("/", (CrearPedidoRequest r, PedidoServicio s) =>
                Respuesta.Manejar(async () =>
                {
                    var creado = await s.CrearAsync(r);
                    return Results.Created($"/pedidos/{creado.Id}", creado);
                }))
                .RequireAuthorization();

            // Gestión interna de pedidos: solo Personal
            var gestion = grupo.MapGroup("").RequireAuthorization("Personal");

            gestion.MapGet("/activos", (PedidoServicio s) =>
                Respuesta.Manejar(async () =>
                    Results.Ok(await s.ObtenerActivosAsync())));

            gestion.MapPatch("/{id:int}/avanzar", (int id, PedidoServicio s) =>
                Respuesta.Manejar(async () =>
                    Results.Ok(await s.AvanzarEstadoAsync(id))));
        }
    }
}
