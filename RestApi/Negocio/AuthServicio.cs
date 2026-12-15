using RestApi.Datos;
using RestApi.Entidades;

namespace RestApi.Negocio
{
    public class AuthServicio(
        IUsuarioRepositorio repo,
        TokenServicio tokens,
        UsuarioServicio usuarios)
    {
        public async Task<LoginRespuesta?> LoginAsync(LoginRequest r)
        {
            var correo = (r.Correo ?? "").Trim().ToLower();
            var u = await repo.ObtenerPorCorreoAsync(correo);

            if (u is null ||
                !BCrypt.Net.BCrypt.Verify(r.Password ?? "", u.PasswordHash))
                return null;

            var (token, expira) = tokens.Crear(u);
            return new LoginRespuesta(token, expira,
                new UsuarioDto(u.Id, u.Nombre, u.Correo, u.Rol, u.Activo));
        }

        public async Task<LoginRespuesta> RegistrarClienteAsync(RegistroClienteRequest r)
        {
            var registro = new RegistroUsuario(
                r.Nombre,
                r.Correo,
                r.Password,
                Roles.Cliente);

            var usuarioDto = await usuarios.RegistrarAsync(registro);

            // Obtenemos la entidad recién creada para generar su token JWT
            var entidad = await repo.ObtenerPorCorreoAsync(usuarioDto.Correo)
                ?? throw new InvalidOperationException("No se pudo iniciar sesión tras el registro.");

            var (token, expira) = tokens.Crear(entidad);
            return new LoginRespuesta(token, expira, usuarioDto);
        }
    }
}
