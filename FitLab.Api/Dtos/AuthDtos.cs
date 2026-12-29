namespace FitLab.Api.Dtos;

// Credenciales que envía el cliente para iniciar sesión
public record LoginRequest(string Usuario, string Clave);

// Datos que devuelve el login: el token y los datos básicos del usuario
public record LoginResponse(string Token, string Usuario, RolUsuario Rol, DateTime Expira);
