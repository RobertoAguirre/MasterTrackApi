using Microsoft.AspNetCore.Mvc;
using MasterTrackAPI.Models;
using MasterTrackAPI.Services;

namespace MasterTrackAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CrmController : ControllerBase
{
    private readonly CrmService _crmService;

    public CrmController(CrmService crmService)
    {
        _crmService = crmService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        try
        {
            var response = await _crmService.LoginAsync(request.Identifier, request.Password);
            
            if (response == null)
                return Unauthorized("Credenciales inválidas");
                
            return Ok(response);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error en login: {ex.Message}");
        }
    }

    [HttpGet("installer/me")]
    public async Task<ActionResult<InstallerInfo>> GetInstallerInfo()
    {
        try
        {
            if (!await _crmService.IsAuthenticatedAsync())
                return Unauthorized("Debe autenticarse primero");

            var installerInfo = await _crmService.GetInstallerInfoAsync();
            
            if (installerInfo == null)
                return NotFound("No se encontró información del instalador");
                
            return Ok(installerInfo);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error obteniendo información: {ex.Message}");
        }
    }

    [HttpPost("logout")]
    public ActionResult Logout()
    {
        try
        {
            _crmService.Logout();
            return Ok("Logout exitoso");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error en logout: {ex.Message}");
        }
    }

    [HttpGet("health")]
    public ActionResult<string> Health()
    {
        return Ok("API funcionando correctamente");
    }
} 