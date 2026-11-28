using LogisticaEnvios.Contratos;
using LogisticaEnvios.Estructuras;
using LogisticaEnvios.Modelos;

namespace LogisticaEnvios.Servicios;

/// <summary>Flota vehicular almacenada en una lista enlazada (memoria dinámica).</summary>
public sealed class Flota : IFlota
{
    private readonly ListaEnlazada<Vehiculo> _vehiculos = new();

    public int Cantidad => _vehiculos.Cantidad;

    public double CapacidadTotalKg
    {
        get
        {
            double total = 0;
            foreach (var vehiculo in _vehiculos)
                total += vehiculo.CapacidadKg;
            return total;
        }
    }

    public void Registrar(Vehiculo vehiculo)
    {
        if (vehiculo is null)
            throw new ArgumentException("El vehículo no puede ser nulo.");
        if (BuscarPorPlaca(vehiculo.Placa) is not null)
            throw new InvalidOperationException($"Ya existe un vehículo con placa {vehiculo.Placa}.");

        _vehiculos.AgregarAlFinal(vehiculo);
    }

    public Vehiculo? BuscarPorPlaca(string placa) =>
        _vehiculos.Buscar(v => string.Equals(v.Placa, placa?.Trim(), StringComparison.OrdinalIgnoreCase));

    public Vehiculo? ObtenerDisponibleConCapacidad(double pesoKg) =>
        _vehiculos.Buscar(v => v.EnServicio && v.CapacidadLibreKg >= pesoKg);

    public IEnumerable<Vehiculo> Recorrer() => _vehiculos;
}
