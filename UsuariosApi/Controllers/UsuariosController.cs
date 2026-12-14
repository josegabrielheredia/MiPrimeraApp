using Microsoft.AspNetCore.Mvc;
using UsuariosApi.Models;

namespace UsuariosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private static readonly List<Usuario> usuarios = new()
    {
        new Usuario { Id = 1, Nombre = "Gabriel", Apellido = "Heredia" },
        new Usuario { Id = 2, Nombre = "Juan", Apellido = "Pérez" }
    };

    [HttpGet]
    public ActionResult<List<Usuario>> ObtenerUsuarios()
    {
        return Ok(usuarios);
    }

    [HttpGet("{id}")]
    public ActionResult<Usuario> ObtenerUsuario(int id)
    {
        var usuario = usuarios.FirstOrDefault(u => u.Id == id);

        if (usuario == null)
            return NotFound();

        return Ok(usuario);
    }

    [HttpPost]
    public ActionResult<Usuario> CrearUsuario(Usuario usuario)
    {
        usuario.Id = usuarios.Count == 0 ? 1 : usuarios.Max(u => u.Id) + 1;

        usuarios.Add(usuario);

        return CreatedAtAction(
            nameof(ObtenerUsuario),
            new { id = usuario.Id },
            usuario);
    }

    [HttpPut("{id}")]
    public IActionResult ActualizarUsuario(int id, Usuario usuarioActualizado)
    {
        var usuario = usuarios.FirstOrDefault(u => u.Id == id);

        if (usuario == null)
            return NotFound();

        usuario.Nombre = usuarioActualizado.Nombre;
        usuario.Apellido = usuarioActualizado.Apellido;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult EliminarUsuario(int id)
    {
        var usuario = usuarios.FirstOrDefault(u => u.Id == id);

        if (usuario == null)
            return NotFound();

        usuarios.Remove(usuario);

        return NoContent();
    }
}
