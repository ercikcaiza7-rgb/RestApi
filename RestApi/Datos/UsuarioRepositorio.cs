using Microsoft.EntityFrameworkCore;
using RestApi.Entidades;

namespace RestApi.Datos
{
    public class UsuarioRepositorio(RestauranteContext db)
    : IUsuarioRepositorio
    {
        public Task<List<Usuario>> ListarAsync() =>
            db.Usuarios.AsNoTracking()
              .OrderBy(u => u.Nombre).ToListAsync();

        public Task<Usuario?> ObtenerPorIdAsync(int id) =>
            db.Usuarios.FindAsync(id).AsTask();

        public Task<Usuario?> ObtenerPorCorreoAsync(string correo) =>
            db.Usuarios.FirstOrDefaultAsync(
                u => u.Correo == correo && u.Activo);

        public Task<bool> ExisteCorreoAsync(string correo) =>
            db.Usuarios.AnyAsync(u => u.Correo == correo);

        public Task<bool> ExisteCorreoAsync(string correo, int idExcluir) =>
            db.Usuarios.AnyAsync(u => u.Correo == correo && u.Id != idExcluir);

        public async Task AgregarAsync(Usuario u)
        {
            db.Usuarios.Add(u);
            await db.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Usuario u)
        {
            var actual = await db.Usuarios.FindAsync(u.Id)
                ?? throw new KeyNotFoundException($"No existe el usuario {u.Id}.");

            actual.Nombre = u.Nombre;
            actual.Correo = u.Correo;
            actual.Rol = u.Rol;
            actual.Activo = u.Activo;

            if (!string.IsNullOrWhiteSpace(u.PasswordHash))
                actual.PasswordHash = u.PasswordHash;

            await db.SaveChangesAsync();
        }
    }
}
