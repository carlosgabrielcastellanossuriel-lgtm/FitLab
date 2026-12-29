using FitLab.Core.Entidades;
using FitLab.Core.Enums;
using FitLab.Core.Excepciones;
using FitLab.Core.Interfaces;
using FitLab.Negocio;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace FitLab.Tests;

public class PagoServicioTest
{
    private readonly Mock<IMembresiaRepositorio> _membresias = new();
    private readonly Mock<IPagoRepositorio> _pagos = new();
    private readonly Mock<IUnidadDeTrabajo> _unidad = new();
    private readonly PagoServicio _servicio;

    public PagoServicioTest()
    {
        _servicio = new PagoServicio(
            _membresias.Object,
            _pagos.Object,
            _unidad.Object,
            NullLogger<PagoServicio>.Instance);
    }

    [Fact]
    public async Task Registrar_MembresiaInexistente_LanzaIdNoEncontradoException()
    {
        _membresias.Setup(m => m.ObtenerPorId(999)).ReturnsAsync((Membresia?)null);

        await Assert.ThrowsAsync<ID_no_encontrado_exception>(() =>
            _servicio.Registrar(999));
    }

    [Fact]
    public async Task Registrar_MembresiaValida_DejaMembresiaActivaYGuarda()
    {
        var cliente = new Cliente(TipoCliente.Regular, "Juan Perez", Rol.Cliente, 25);
        var membresia = new Membresia(TipoMembresia.Mensual, cliente);
        _membresias.Setup(m => m.ObtenerPorId(1)).ReturnsAsync(membresia);

        var pago = await _servicio.Registrar(1);

        Assert.NotNull(pago);
        Assert.Equal(Estado_membresia.Activo, membresia.Estado);
        _unidad.Verify(u => u.Guardar(), Times.Once);
    }

    [Fact]
    public async Task IngresosDelMes_Mes13_LanzaReglaNegocioException()
    {
        await Assert.ThrowsAsync<Regla_negocio_exception>(() =>
            _servicio.IngresosDelMes(2026, 13));
    }
}
