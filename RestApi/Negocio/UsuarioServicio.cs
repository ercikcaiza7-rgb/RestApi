using RestApi.Datos;
using RestApi.Entidades;

namespace RestApi.Negocio
{
    public class UsuarioServicio(IUsuarioRepositorio repo)
    {
        public async Task<List<UsuarioDto>> ListarAsync() =>
            (await repo.ListarAsync()).Select(ADto).ToList();

        public async Task<UsuarioDto> RegistrarAsync(RegistroUsuario r)
        {
            var (nombre, correo) = ValidarNombreYCorreo(r.Nombre, r.Correo);
            ValidarPassword(r.Password);
            var rol = ValidarRol(r.Rol);

            if (await repo.ExisteCorreoAsync(correo))
                throw new InvalidOperationException(
                    "Ese correo ya está registrado.");      // 409

            var u = new Usuario
            {
                Nombre = nombre,
                Correo = correo,
                Rol = rol,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(r.Password)
            };
            await repo.AgregarAsync(u);
            return ADto(u);
        }

        public async Task<UsuarioDto> ActualizarAsync(int id, ActualizarUsuarioRequest req)
        {
            var u = await repo.ObtenerPorIdAsync(id)
                ?? throw new KeyNotFoundException($"No existe el usuario {id}.");

            var (nombre, correo) = ValidarNombreYCorreo(req.Nombre, req.Correo);
            var rol = ValidarRol(req.Rol);

            if (await repo.ExisteCorreoAsync(correo, id))
                throw new InvalidOperationException(
                    "Ese correo ya está registrado.");      // 409

            if (!string.IsNullOrWhiteSpace(req.Password))
            {
                ValidarPassword(req.Password);
                u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password);
            }

            u.Nombre = nombre;
            u.Correo = correo;
            u.Rol = rol;
            if (req.Activo.HasValue)
                u.Activo = req.Activo.Value;

            await repo.ActualizarAsync(u);
            return ADto(u);
        }

        public async Task<UsuarioDto> CambiarEstadoAsync(int id, bool activo)
        {
            var u = await repo.ObtenerPorIdAsync(id)
                ?? throw new KeyNotFoundException($"No existe el usuario {id}.");

            u.Activo = activo;
            await repo.ActualizarAsync(u);
            return ADto(u);
        }

        private static (string Nombre, string Correo) ValidarNombreYCorreo(string? nombre, string? correo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@'))
                throw new ArgumentException("El correo no es válido.");

            return (nombre.Trim(), correo.Trim().ToLower());
        }

        private static void ValidarPassword(string? password)
        {
            if (password is null || password.Length < 8)
                throw new ArgumentException("Mínimo 8 caracteres.");
        }

        private static string ValidarRol(string? rol)
        {
            var rolValido = Roles.Todos.FirstOrDefault(x =>
                string.Equals(x, rol?.Trim(), StringComparison.OrdinalIgnoreCase));

            if (rolValido is null)
                throw new ArgumentException(
                    $"Rol válido: {string.Join(", ", Roles.Todos)}.");

            return rolValido;
        }

        // Convierte la entidad en DTO: el hash se queda aquí
        private static UsuarioDto ADto(Usuario u) =>
            new(u.Id, u.Nombre, u.Correo, u.Rol, u.Activo);
    }
}
