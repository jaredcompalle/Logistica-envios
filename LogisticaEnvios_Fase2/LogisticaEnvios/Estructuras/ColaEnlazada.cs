namespace LogisticaEnvios.Estructuras;

/// <summary>
/// Cola FIFO sobre nodos enlazados (memoria dinámica): consume un nodo por elemento
/// y no tiene límite fijo de tamaño. Todas las operaciones son O(1).
/// </summary>
public sealed class ColaEnlazada<T> : ICola<T>
{
    private NodoEnlazado<T>? _frente;
    private NodoEnlazado<T>? _final;

    public int Cantidad { get; private set; }

    public bool EstaVacia => Cantidad == 0;

    public void Encolar(T elemento)
    {
        var nodo = new NodoEnlazado<T>(elemento);
        if (_final is null)
        {
            _frente = nodo;
            _final = nodo;
        }
        else
        {
            _final.Siguiente = nodo;
            _final = nodo;
        }
        Cantidad++;
    }

    public T Desencolar()
    {
        if (_frente is null)
            throw new InvalidOperationException("La cola está vacía.");

        var nodo = _frente;
        _frente = nodo.Siguiente;
        if (_frente is null)
            _final = null;

        nodo.Siguiente = null;
        Cantidad--;
        return nodo.Dato;
    }

    public T VerFrente()
    {
        if (_frente is null)
            throw new InvalidOperationException("La cola está vacía.");
        return _frente.Dato;
    }

    public IEnumerable<T> Recorrer()
    {
        var actual = _frente;
        while (actual is not null)
        {
            yield return actual.Dato;
            actual = actual.Siguiente;
        }
    }
}
