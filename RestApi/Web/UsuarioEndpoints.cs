using RestApi.Entidades;
using RestApi.Negocio;

namespace RestApi.Web
{
    public static class UsuarioEndpoints
    {
        public static void MapUsuarioEndpoints(
            this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/usuarios").RequireAuthorization("SoloAdmin");

            // GET /usuarios → 200 con la lista de UsuarioDto
            g.MapGet("", async (UsuarioServicio s) =>
                Results.Ok(await s.ListarAsync()));

            // POST /usuarios → 201, 400 o 409
            g.MapPost("", (RegistroUsuario r, UsuarioServicio s) =>
                Respuesta.Manejar(async () =>
                {
                    var u = await s.RegistrarAsync(r);
                    return Results.Created($"/usuarios/{u.Id}", u);
                }));

            // PUT /usuarios/{id} → 200, 400, 404 o 409
            g.MapPut("/{id:int}", (int id, ActualizarUsuarioRequest req, UsuarioServicio s) =>
                Respuesta.Manejar(async () =>
                    Results.Ok(await s.ActualizarAsync(id, req))));

            // PATCH /usuarios/{id}/estado → 200 o 404
            g.MapPatch("/{id:int}/estado", (int id, CambiarEstadoUsuarioRequest req, UsuarioServicio s) =>
                Respuesta.Manejar(async () =>
                    Results.Ok(await s.CambiarEstadoAsync(id, req.Activo))));
        }
    }
}
