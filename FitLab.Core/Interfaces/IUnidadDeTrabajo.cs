namespace FitLab.Core.Interfaces;

// Agrupa los repositorios para confirmar todos los cambios en la base de datos de una sola vez
public interface IUnidadDeTrabajo
{
    // Guarda en la base de datos todos los cambios pendientes
    Task Guardar();
}
