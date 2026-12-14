using System.Net.Http.Json;
using Microsoft.Maui.Devices;
using MiPrimeraApp.Models;

namespace MiPrimeraApp.Services;

public class UsuarioApiService
{
    private readonly HttpClient _httpClient;

    public UsuarioApiService()
    {
        string direccion = DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5000/"
            : "http://localhost:5000/";

        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(direccion)
        };
    }

    public async Task<List<Usuario>> ObtenerUsuariosAsync()
    {
        var usuarios = await _httpClient
            .GetFromJsonAsync<List<Usuario>>("api/usuarios");

        return usuarios ?? new List<Usuario>();
    }
}
