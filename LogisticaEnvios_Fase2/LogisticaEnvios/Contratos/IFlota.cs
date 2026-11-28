using LogisticaEnvios.Modelos;

namespace LogisticaEnvios.Contratos;

/// <summary>Contrato de la flota vehicular. La Fase 3 la usará para asignar carga desde la cola de prioridad.</summary>
public interface IFlota
{
    int Cantidad { get; }

    double CapacidadTotalKg { get; }

    /// <summary>Registra un vehículo; rechaza placas repetidas.</summary>
    void Registrar(Vehiculo vehiculo);

    Vehiculo? BuscarPorPlaca(string placa);

    /// <summary>Primer vehículo en servicio con al menos <paramref name="pesoKg"/> de capacidad libre; null si no hay.</summary>
    Vehiculo? ObtenerDisponibleConCapacidad(double pesoKg);

    IEnumerable<Vehiculo> Recorrer();
}
