namespace RestApi.Entidades
{
    public record PedidoActivoDto(
        int Id,
        int Mesa,
        string Estado,
        decimal Total
    );

    public record ItemPedidoRequest(
        int PlatoId,
        int Cantidad
    );

    public record CrearPedidoRequest(
        int MesaId,
        List<ItemPedidoRequest> Items
    );
}
