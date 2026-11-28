namespace LogisticaEnvios.Modelos;

/// <summary>Vehículo de la flota con control de carga útil.</summary>
public sealed class Vehiculo
{
    public string Placa { get; }

    public TipoVehiculo Tipo { get; }

    public double CapacidadKg { get; }

    public double CargaActualKg { get; private set; }

    /// <summary>false cuando el vehículo está en taller o fuera de servicio.</summary>
    public bool EnServicio { get; set; } = true;

    public double CapacidadLibreKg => CapacidadKg - CargaActualKg;

    public Vehiculo(string placa, TipoVehiculo tipo, double capacidadKg)
    {
        Placa = Validar.NoVacio(placa, "La placa").ToUpperInvariant();
        Tipo = tipo;
        CapacidadKg = Validar.Positivo(capacidadKg, "La capacidad");
    }

    public bool PuedeCargar(double pesoKg) => pesoKg > 0 && pesoKg <= CapacidadLibreKg;

    public void Cargar(double pesoKg)
    {
        Validar.Positivo(pesoKg, "El peso a cargar");
        if (!EnServicio)
            throw new InvalidOperationException($"El vehículo {Placa} está fuera de servicio.");
        if (pesoKg > CapacidadLibreKg)
            throw new InvalidOperationException(
                $"El vehículo {Placa} no tiene capacidad: libre {CapacidadLibreKg:0.##} kg, solicitado {pesoKg:0.##} kg.");

        CargaActualKg += pesoKg;
    }

    public void Descargar(double pesoKg)
    {
        Validar.Positivo(pesoKg, "El peso a descargar");
        if (pesoKg > CargaActualKg)
            throw new InvalidOperationException("No se puede descargar más peso del que lleva el vehículo.");

        CargaActualKg -= pesoKg;
    }

    public override string ToString() =>
        $"[{Placa}] {Tipo} | {CapacidadKg:0.##} kg | carga {CargaActualKg:0.##} kg" + (EnServicio ? "" : " | FUERA DE SERVICIO");
}
