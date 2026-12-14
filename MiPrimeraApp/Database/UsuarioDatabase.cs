using SQLite;
using Microsoft.Maui.Storage;
using MiPrimeraApp.Models;

namespace MiPrimeraApp.Database;

public class UsuarioDatabase
{
    private readonly SQLiteAsyncConnection _database;
    private readonly Task _inicializacion;

    public UsuarioDatabase()
    {
        string ruta = Path.Combine(
            FileSystem.AppDataDirectory,
            "usuarios.db3"
        );

        _database = new SQLiteAsyncConnection(ruta);
        _inicializacion = _database.CreateTableAsync<Usuario>();
    }

    // READ: Obtener todos los usuarios
    public async Task<List<Usuario>> ObtenerUsuariosAsync()
    {
        await _inicializacion;

        return await _database.Table<Usuario>()
            .OrderBy(u => u.Id)
            .ToListAsync();
    }

    // CREATE / UPDATE: Guardar usuario
    public async Task<int> GuardarUsuarioAsync(Usuario usuario)
    {
        await _inicializacion;

        if (usuario.Id != 0)
        {
            return await _database.UpdateAsync(usuario);
        }

        return await _database.InsertAsync(usuario);
    }

    // DELETE: Eliminar usuario
    public async Task<int> EliminarUsuarioAsync(Usuario usuario)
    {
        await _inicializacion;

        return await _database.DeleteAsync(usuario);
    }
}
