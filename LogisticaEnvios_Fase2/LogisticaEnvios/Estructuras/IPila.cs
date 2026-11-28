namespace LogisticaEnvios.Estructuras;

/// <summary>
/// Contrato de una pila LIFO. Se implementará en la Fase 3 como historial de auditoría
/// con operaciones revertibles (Integrante B).
/// </summary>
public interface IPila<T>
{
    int Cantidad { get; }

    bool EstaVacia { get; }

    /// <summary>Coloca un elemento en la cima.</summary>
    void Apilar(T elemento);

    /// <summary>Extrae la cima. Lanza InvalidOperationException si la pila está vacía.</summary>
    T Desapilar();

    /// <summary>Consulta la cima sin extraerla. Lanza InvalidOperationException si está vacía.</summary>
    T VerCima();
}
