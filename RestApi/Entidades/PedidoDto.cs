namespace RestApi.Entidades
{
    public record PedidoActivoDto(
        int Id,
        int Mesa,
        string Estado,
        decimal Total
    );
}
