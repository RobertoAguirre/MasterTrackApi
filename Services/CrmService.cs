using System.Text;
using System.Text.Json;
using MasterTrackAPI.Models;

namespace MasterTrackAPI.Services;

public class CrmService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private string? _authToken;

    public CrmService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        
        // Configurar la URL base de la API externa
        _httpClient.BaseAddress = new Uri("http://201.144.124.57:5400/crmcoredev/api/");
    }

    public async Task<LoginResponse?> LoginAsync(string identifier, string password)
    {
        try
        {
            var loginRequest = new LoginRequest
            {
                UserType = "Installer",
                Identifier = identifier,
                Password = password
            };

            var json = JsonSerializer.Serialize(loginRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("Auth/login", content);
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent);
                _authToken = loginResponse?.Token;
                return loginResponse;
            }
            
            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error en login: {ex.Message}");
        }
    }

    public async Task<InstallerInfo?> GetInstallerInfoAsync()
    {
        try
        {
            if (string.IsNullOrEmpty(_authToken))
            {
                throw new Exception("No hay token de autenticación. Debe hacer login primero.");
            }

            _httpClient.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken);

            var response = await _httpClient.GetAsync("Installer/me");
            
            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var installerInfo = JsonSerializer.Deserialize<InstallerInfo>(responseContent);
                return installerInfo;
            }
            
            return null;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error obteniendo información del instalador: {ex.Message}");
        }
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        return !string.IsNullOrEmpty(_authToken);
    }

    public void Logout()
    {
        _authToken = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }
} 