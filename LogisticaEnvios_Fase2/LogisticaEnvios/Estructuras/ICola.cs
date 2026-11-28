namespace LogisticaEnvios.Estructuras;

/// <summary>Contrato de una cola FIFO (primero en entrar, primero en salir).</summary>
public interface ICola<T>
{
    int Cantidad { get; }

    bool EstaVacia { get; }

    /// <summary>Inserta al final de la cola.</summary>
    void Encolar(T elemento);

    /// <summary>Extrae el elemento del frente. Lanza InvalidOperationException si está vacía.</summary>
    T Desencolar();

    /// <summary>Consulta el frente sin extraerlo. Lanza InvalidOperationException si está vacía.</summary>
    T VerFrente();

    /// <summary>Recorre los elementos del frente al final sin modificarlos.</summary>
    IEnumerable<T> Recorrer();
}
