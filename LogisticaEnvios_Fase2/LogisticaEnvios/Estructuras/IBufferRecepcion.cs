namespace LogisticaEnvios.Estructuras;

/// <summary>
/// Buffer de recepción de paquetería: cola FIFO con información de capacidad y memoria,
/// de modo que la variante estática y la dinámica sean intercambiables.
/// </summary>
public interface IBufferRecepcion<T> : ICola<T>
{
    /// <summary>Nombre descriptivo de la estrategia de memoria.</summary>
    string Nombre { get; }

    /// <summary>Capacidad máxima; null si el buffer no tiene límite fijo.</summary>
    int? Capacidad { get; }

    /// <summary>Indica si ya no admite más elementos.</summary>
    bool EstaLleno { get; }

    /// <summary>Memoria principal estimada, en bytes, según <see cref="ModeloMemoria"/>.</summary>
    long MemoriaEstimadaBytes { get; }
}
