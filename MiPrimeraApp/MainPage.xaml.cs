
using System.Collections.ObjectModel;
using System.Linq;
using MiPrimeraApp.Models;
using MiPrimeraApp.Database;
using MiPrimeraApp.Services;
using Plugin.Maui.Audio;

namespace MiPrimeraApp;

public partial class MainPage : ContentPage
{
    private readonly UsuarioDatabase _database = new();

    private readonly UsuarioApiService _apiService = new();

    private ObservableCollection<Usuario> usuarios = new();

    private Usuario? usuarioSeleccionado;

    // Reproductor multimedia
    private IAudioPlayer? _audioPlayer;
    private Stream? _audioStream;

    public MainPage()
    {
        InitializeComponent();

        usuariosCollection.ItemsSource = usuarios;

        // Consultar usuarios desde nuestra REST API
        _ = CargarUsuariosDesdeApiAsync();
    }

    // READ: Obtener usuarios desde la REST API
    private async Task CargarUsuariosDesdeApiAsync()
    {
        try
        {
            var lista = await _apiService.ObtenerUsuariosAsync();

            usuarios.Clear();

            foreach (var usuario in lista)
            {
                usuarios.Add(usuario);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error de conexión",
                $"No se pudieron obtener los usuarios desde la API: {ex.Message}",
                "Aceptar");
        }
    }

    // READ: Cargar usuarios desde SQLite
    private async Task CargarUsuariosAsync()
    {
        try
        {
            var lista = await _database.ObtenerUsuariosAsync();

            usuarios.Clear();

            foreach (var usuario in lista)
            {
                usuarios.Add(usuario);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                $"No se pudieron cargar los usuarios: {ex.Message}",
                "Aceptar");
        }
    }

    // CREATE: Registrar usuario en SQLite
    private async void OnRegistrarClicked(object sender, EventArgs e)
    {
        string nombre = nombreEntry.Text?.Trim() ?? "";
        string apellido = apellidoEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(nombre) ||
            string.IsNullOrWhiteSpace(apellido))
        {
            await DisplayAlert(
                "Atención",
                "Debe completar el nombre y el apellido.",
                "Aceptar");

            return;
        }

        try
        {
            Usuario nuevoUsuario = new Usuario
            {
                Nombre = nombre,
                Apellido = apellido
            };

            await _database.GuardarUsuarioAsync(nuevoUsuario);

            usuarios.Add(nuevoUsuario);

            LimpiarFormulario();

            await DisplayAlert(
                "Éxito",
                "Usuario registrado correctamente en SQLite.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "Aceptar");
        }
    }

    // READ: Seleccionar usuario
    private void OnUsuarioSeleccionado(
        object sender,
        SelectionChangedEventArgs e)
    {
        usuarioSeleccionado =
            e.CurrentSelection.FirstOrDefault() as Usuario;

        if (usuarioSeleccionado != null)
        {
            nombreEntry.Text = usuarioSeleccionado.Nombre;
            apellidoEntry.Text = usuarioSeleccionado.Apellido;
        }
    }

    // UPDATE: Actualizar usuario en SQLite
    private async void OnActualizarClicked(object sender, EventArgs e)
    {
        if (usuarioSeleccionado == null)
        {
            await DisplayAlert(
                "Atención",
                "Seleccione un usuario de la lista.",
                "Aceptar");

            return;
        }

        string nombre = nombreEntry.Text?.Trim() ?? "";
        string apellido = apellidoEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(nombre) ||
            string.IsNullOrWhiteSpace(apellido))
        {
            await DisplayAlert(
                "Atención",
                "Debe completar el nombre y el apellido.",
                "Aceptar");

            return;
        }

        try
        {
            int indice = usuarios.IndexOf(usuarioSeleccionado);

            Usuario usuarioActualizado = new Usuario
            {
                Id = usuarioSeleccionado.Id,
                Nombre = nombre,
                Apellido = apellido
            };

            await _database.GuardarUsuarioAsync(usuarioActualizado);

            if (indice >= 0)
            {
                usuarios[indice] = usuarioActualizado;
            }

            LimpiarFormulario();

            await DisplayAlert(
                "Éxito",
                "Usuario actualizado correctamente en SQLite.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "Aceptar");
        }
    }

    // DELETE: Eliminar usuario de SQLite
    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        if (usuarioSeleccionado == null)
        {
            await DisplayAlert(
                "Atención",
                "Seleccione un usuario para eliminar.",
                "Aceptar");

            return;
        }

        bool confirmar = await DisplayAlert(
            "Confirmar eliminación",
            "¿Está seguro de que desea eliminar este usuario?",
            "Sí",
            "No");

        if (!confirmar)
            return;

        try
        {
            await _database.EliminarUsuarioAsync(usuarioSeleccionado);

            usuarios.Remove(usuarioSeleccionado);

            LimpiarFormulario();

            await DisplayAlert(
                "Éxito",
                "Usuario eliminado correctamente de SQLite.",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "Aceptar");
        }
    }

    // Limpiar formulario
    private void OnLimpiarClicked(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        nombreEntry.Text = string.Empty;
        apellidoEntry.Text = string.Empty;

        usuarioSeleccionado = null;

        usuariosCollection.SelectedItem = null;
    }

    // MULTIMEDIA: Cargar el archivo de audio
    private async Task CargarReproductorAsync()
    {
        if (_audioPlayer != null)
            return;

        _audioStream = await FileSystem.OpenAppPackageFileAsync(
            "audio_actividad.mpeg");

        _audioPlayer = AudioManager.Current.CreatePlayer(_audioStream);
    }

    // MULTIMEDIA: Reproducir audio
    private async void OnReproducirAudioClicked(
        object sender,
        EventArgs e)
    {
        try
        {
            await CargarReproductorAsync();

            _audioPlayer!.Play();

            estadoAudioLabel.Text = "Estado: reproduciendo audio";
        }
        catch (Exception ex)
        {
            estadoAudioLabel.Text = "No se pudo reproducir el audio";

            await DisplayAlert(
                "Error multimedia",
                ex.Message,
                "Aceptar");
        }
    }

    // MULTIMEDIA: Pausar audio
    private async void OnPausarAudioClicked(
        object sender,
        EventArgs e)
    {
        if (_audioPlayer == null)
        {
            await DisplayAlert(
                "Aviso",
                "Primero debe iniciar la reproducción.",
                "Aceptar");

            return;
        }

        _audioPlayer.Pause();

        estadoAudioLabel.Text = "Estado: audio pausado";
    }

    // MULTIMEDIA: Detener audio
    private async void OnDetenerAudioClicked(
        object sender,
        EventArgs e)
    {
        if (_audioPlayer == null)
        {
            await DisplayAlert(
                "Aviso",
                "No hay ningún audio reproduciéndose.",
                "Aceptar");

            return;
        }

        _audioPlayer.Stop();

        estadoAudioLabel.Text = "Estado: reproducción detenida";
    }

    // Liberar recursos multimedia al salir de la página
    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _audioPlayer?.Dispose();
        _audioPlayer = null;

        _audioStream?.Dispose();
        _audioStream = null;
    }
}
