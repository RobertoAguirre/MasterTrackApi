namespace MasterTrackAPI.Models;

// Modelo para la respuesta de login
public class LoginRequest
{
    public string UserType { get; set; } = "Installer";
    public string Identifier { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public UserInfo User { get; set; } = new();
}

public class UserInfo
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
}

// Modelo para la información del instalador
public class InstallerInfo
{
    public int InstallerId { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int Priority { get; set; }
    public LocationInfo Location { get; set; } = new();
    public string Comments { get; set; } = string.Empty;
    public List<string> Phones { get; set; } = new();
}

public class LocationInfo
{
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Companies { get; set; } = string.Empty;
} 