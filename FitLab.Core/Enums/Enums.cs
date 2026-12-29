namespace FitLab.Core.Enums;

public enum TipoCliente
{
    Regular,
    Estudiante,
    Premium
}

public enum TipoMembresia
{
    Mensual,
    Trimestral,
    Anual
}

public enum Rol
{
    Cliente,
    Coach
}

// Semáforo de pago de una membresía según su vencimiento
public enum SemaforoPago
{
    Verde,
    Amarillo,
    Rojo
}

// Roles de los usuarios que pueden entrar al sistema
public enum RolUsuario
{
    Dueno,
    Recepcion
}