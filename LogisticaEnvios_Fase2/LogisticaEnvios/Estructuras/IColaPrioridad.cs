namespace LogisticaEnvios.Estructuras;

/// <summary>
/// Contrato de una cola de prioridad. Se implementará en la Fase 3 (montículo binario o
/// lista enlazada ordenada) para el despacho express vs. estándar (Integrante B).
/// </summary>
public interface IColaPrioridad<T>
{
    int Cantidad { get; }

    bool EstaVacia { get; }

    /// <summary>
    /// Inserta un elemento. Un valor de prioridad mayor se despacha antes; a igual prioridad
    /// se respeta el orden de llegada.
    /// </summary>
    void Encolar(T elemento, int prioridad);

    /// <summary>Extrae el elemento de mayor prioridad. Lanza InvalidOperationException si está vacía.</summary>
    T Desencolar();

    /// <summary>Consulta el elemento de mayor prioridad sin extraerlo.</summary>
    T VerFrente();
}
