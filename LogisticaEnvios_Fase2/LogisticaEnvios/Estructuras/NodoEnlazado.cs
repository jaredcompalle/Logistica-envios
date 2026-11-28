namespace LogisticaEnvios.Estructuras;

/// <summary>
/// Nodo genérico de una estructura enlazada simple. Cada nodo se reserva en el montículo
/// (memoria dinámica) y guarda una referencia al dato y otra al nodo siguiente.
/// </summary>
/// <typeparam name="T">Tipo del dato almacenado.</typeparam>
public sealed class NodoEnlazado<T>
{
    /// <summary>Dato almacenado en el nodo.</summary>
    public T Dato { get; set; }

    /// <summary>Referencia al siguiente nodo (null si es el último).</summary>
    public NodoEnlazado<T>? Siguiente { get; set; }

    public NodoEnlazado(T dato)
    {
        Dato = dato;
    }
}
