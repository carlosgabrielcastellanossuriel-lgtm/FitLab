using FitLab.Core.Entidades;
using FitLab.Core.Enums;
using FitLab.Core.Excepciones;
using FitLab.Core.Interfaces;
using FitLab.Negocio;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace FitLab.Tests;

public class ClienteServicioTest
{
    private readonly Mock<IClienteRepositorio> _clientes = new();
    private readonly Mock<IUnidadDeTrabajo> _unidad = new();
    private readonly ClienteServicio _servicio;

    public ClienteServicioTest()
    {
        _servicio = new ClienteServicio(
            _clientes.Object,
            _unidad.Object,
            NullLogger<ClienteServicio>.Instance);
    }

    [Fact]
    public async Task Registrar_NombreVacio_LanzaReglaNegocioException()
    {
        await Assert.ThrowsAsync<Regla_negocio_exception>(() =>
            _servicio.Registrar("", 25, TipoCliente.Regular, Rol.Cliente, TipoMembresia.Mensual));
    }

    [Fact]
    public async Task Registrar_DatosValidos_AgregaClienteYGuarda()
    {
        var cliente = await _servicio.Registrar(
            "Juan Perez",
            25,
            TipoCliente.Regular,
            Rol.Cliente,
            TipoMembresia.Mensual);

        Assert.NotNull(cliente);
        _clientes.Verify(c => c.Agregar(It.IsAny<Cliente>()), Times.Once);
        _unidad.Verify(u => u.Guardar(), Times.Once);
    }

    [Fact]
    public async Task ObtenerPorId_Inexistente_LanzaIdNoEncontradoException()
    {
        _clientes.Setup(c => c.ObtenerPorId(999)).ReturnsAsync((Cliente?)null);

        await Assert.ThrowsAsync<ID_no_encontrado_exception>(() =>
            _servicio.ObtenerPorId(999));
    }
}
