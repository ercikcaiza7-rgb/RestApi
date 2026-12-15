namespace RestApi.Entidades
{
    public record RegistroUsuario(
    string Nombre, string Correo,
    string Password, string Rol);

    // Lo que SALE de la API: sin PasswordHash
    public record UsuarioDto(
        int Id, string Nombre, string Correo, string Rol, bool Activo = true);

    public record ActualizarUsuarioRequest(
        string Nombre,
        string Correo,
        string Rol,
        bool? Activo = null,
        string? Password = null);

    public record CambiarEstadoUsuarioRequest(bool Activo);
}
