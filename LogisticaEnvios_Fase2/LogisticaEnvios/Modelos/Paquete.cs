namespace LogisticaEnvios.Modelos;

/// <summary>
/// Paquete identificado por su número de guía (clave del índice ABB/Hash de la Fase 4).
/// Referencia su destino solo por identificador de nodo para no acoplarse al módulo de red.
/// </summary>
public sealed class Paquete
{
    public string Guia { get; }

    public double PesoKg { get; }

    public string CodigoPostal { get; }

    public PrioridadEnvio Prioridad { get; }

    public int IdNodoDestino { get; }

    public EstadoPaquete Estado { get; private set; } = EstadoPaquete.Recibido;

    public Paquete(string guia, double pesoKg, string codigoPostal, PrioridadEnvio prioridad, int idNodoDestino)
    {
        Guia = Validar.NoVacio(guia, "El número de guía").ToUpperInvariant();
        PesoKg = Validar.Positivo(pesoKg, "El peso");
        CodigoPostal = Validar.CodigoPostal(codigoPostal);
        Prioridad = prioridad;
        IdNodoDestino = Validar.IdPositivo(idNodoDestino, "El nodo de destino");
    }

    /// <summary>Cambia el estado exigiendo que el flujo avance (no se reabre un paquete entregado).</summary>
    public void CambiarEstado(EstadoPaquete nuevo)
    {
        if (Estado == EstadoPaquete.Entregado || Estado == EstadoPaquete.Devuelto)
            throw new InvalidOperationException($"El paquete {Guia} ya está cerrado ({Estado}).");
        Estado = nuevo;
    }

    public override string ToString() =>
        $"{Guia} | {PesoKg:0.##} kg | CP {CodigoPostal} | {Prioridad} | {Estado}";
}
