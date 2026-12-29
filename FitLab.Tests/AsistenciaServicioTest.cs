using FitLab.Core.Entidades;
using FitLab.Core.Enums;
using FitLab.Core.Excepciones;
using FitLab.Core.Interfaces;
using FitLab.Negocio;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace FitLab.Tests;

public class AsistenciaServicioTest
{
    private readonly Mock<IClienteRepositorio> _clientes = new();
    private readonly Mock<IAsistenciaRepositorio> _asistencias = new();
    private readonly Mock<ISesionRepositorio> _sesiones = new();
    private readonly Mock<IUnidadDeTrabajo> _unidad = new();
    private readonly AsistenciaServicio _servicio;

    public AsistenciaServicioTest()
    {
        _servicio = new AsistenciaServicio(
            _clientes.Object,
            _asistencias.Object,
            _sesiones.Object,
            _unidad.Object,
            NullLogger<AsistenciaServicio>.Instance);
    }

    // Crea un cliente con su membresía ya asignada (sin pagar si pagada es false)
    private static Cliente CrearClienteConMembresia(bool pagada)
    {
        var cliente = new Cliente(TipoCliente.Regular, "Juan Perez", Rol.Cliente, 25);
        var membresia = new Membresia(TipoMembresia.Mensual, cliente);
        cliente.asignar_membresia(membresia);

        if (pagada)
        {
            membresia.RegistrarPago();
        }

        return cliente;
    }

    [Fact]
    public async Task Registrar_MembresiaSinPagar_LanzaReglaNegocioException()
    {
        var cliente = CrearClienteConMembresia(pagada: false);
        _clientes.Setup(c => c.ObtenerPorId(1)).ReturnsAsync(cliente);

        await Assert.ThrowsAsync<Regla_negocio_exception>(() =>
            _servicio.Registrar(1));
    }

    [Fact]
    public async Task Registrar_MembresiaPagada_AgregaAsistenciaYSesionYGuarda()
    {
        var cliente = CrearClienteConMembresia(pagada: true);
        _clientes.Setup(c => c.ObtenerPorId(1)).ReturnsAsync(cliente);
        _sesiones.Setup(s => s.ObtenerActivaDeCliente(1)).ReturnsAsync((Sesion?)null);

        var asistencia = await _servicio.Registrar(1);

        Assert.NotNull(asistencia);
        _asistencias.Verify(a => a.Agregar(It.IsAny<Asistencia>()), Times.Once);
        _sesiones.Verify(s => s.Agregar(It.IsAny<Sesion>()), Times.Once);
        _unidad.Verify(u => u.Guardar(), Times.Once);
    }
}
