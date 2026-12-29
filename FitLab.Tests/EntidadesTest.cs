using FitLab.Core.Entidades;
using FitLab.Core.Enums;

namespace FitLab.Tests;

public class EntidadesTest
{
    // Crea un cliente con el tipo indicado para usarlo como propietario de una membresía
    private static Cliente CrearCliente(TipoCliente tipo)
    {
        return new Cliente(tipo, "Juan Perez", Rol.Cliente, 25);
    }

    [Theory]
    [InlineData(TipoCliente.Regular, TipoMembresia.Mensual, 1500)]
    [InlineData(TipoCliente.Estudiante, TipoMembresia.Mensual, 1275)]
    [InlineData(TipoCliente.Premium, TipoMembresia.Mensual, 1875)]
    [InlineData(TipoCliente.Regular, TipoMembresia.Trimestral, 4000)]
    [InlineData(TipoCliente.Regular, TipoMembresia.Anual, 14000)]
    public void Tarifa_TipoClienteYMembresia_DevuelveTarifaEsperada(
        TipoCliente tipoCliente,
        TipoMembresia tipoMembresia,
        decimal tarifaEsperada)
    {
        var cliente = CrearCliente(tipoCliente);
        var membresia = new Membresia(tipoMembresia, cliente);

        Assert.Equal(tarifaEsperada, membresia.tarifa);
    }

    [Fact]
    public void Membresia_Nueva_EstadoInactivoYNoVigente()
    {
        var cliente = CrearCliente(TipoCliente.Regular);
        var membresia = new Membresia(TipoMembresia.Mensual, cliente);

        Assert.Equal(Estado_membresia.Inactivo, membresia.Estado);
        Assert.False(membresia.EstaVigente);
    }

    [Fact]
    public void RegistrarPago_MembresiaNuevaMensual_ActivaYVenceEnAlMenos28Dias()
    {
        var cliente = CrearCliente(TipoCliente.Regular);
        var membresia = new Membresia(TipoMembresia.Mensual, cliente);

        membresia.RegistrarPago();

        Assert.Equal(Estado_membresia.Activo, membresia.Estado);
        Assert.True(membresia.EstaVigente);
        Assert.True(membresia.fecha_vencimiento >= DateTime.Today.AddDays(28));
    }

    [Fact]
    public void RegistrarPago_DosVecesSeguidas_SegundoVencimientoEsUnMesDespues()
    {
        var cliente = CrearCliente(TipoCliente.Regular);
        var membresia = new Membresia(TipoMembresia.Mensual, cliente);

        membresia.RegistrarPago();
        var primerVencimiento = membresia.fecha_vencimiento;

        membresia.RegistrarPago();

        Assert.Equal(primerVencimiento.AddMonths(1), membresia.fecha_vencimiento);
    }

    [Fact]
    public void Semaforo_MembresiaNueva_EsRojo()
    {
        var cliente = CrearCliente(TipoCliente.Regular);
        var membresia = new Membresia(TipoMembresia.Mensual, cliente);

        Assert.Equal(SemaforoPago.Rojo, membresia.Semaforo);
    }

    [Fact]
    public void Semaforo_MensualPagada_EsVerde()
    {
        var cliente = CrearCliente(TipoCliente.Regular);
        var membresia = new Membresia(TipoMembresia.Mensual, cliente);

        membresia.RegistrarPago();

        Assert.Equal(SemaforoPago.Verde, membresia.Semaforo);
    }
}
