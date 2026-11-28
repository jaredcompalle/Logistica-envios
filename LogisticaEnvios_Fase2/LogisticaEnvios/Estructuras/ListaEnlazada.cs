using System.Collections;

namespace LogisticaEnvios.Estructuras;

/// <summary>
/// Lista enlazada simple con referencias a cabeza y cola, implementada desde cero
/// (sin usar List&lt;T&gt; ni LinkedList&lt;T&gt;).
/// </summary>
public sealed class ListaEnlazada<T> : IListaEnlazada<T>
{
    private NodoEnlazado<T>? _cabeza;
    private NodoEnlazado<T>? _cola;

    public int Cantidad { get; private set; }

    public bool EstaVacia => Cantidad == 0;

    public void AgregarAlInicio(T dato)
    {
        var nodo = new NodoEnlazado<T>(dato) { Siguiente = _cabeza };
        _cabeza = nodo;
        _cola ??= nodo;
        Cantidad++;
    }

    public void AgregarAlFinal(T dato)
    {
        var nodo = new NodoEnlazado<T>(dato);
        if (_cola is null)
        {
            _cabeza = nodo;
            _cola = nodo;
        }
        else
        {
            _cola.Siguiente = nodo;
            _cola = nodo;
        }
        Cantidad++;
    }

    public bool Eliminar(Predicate<T> criterio)
    {
        ArgumentNullException.ThrowIfNull(criterio);

        NodoEnlazado<T>? anterior = null;
        var actual = _cabeza;
        while (actual is not null)
        {
            if (criterio(actual.Dato))
            {
                if (anterior is null)
                    _cabeza = actual.Siguiente;
                else
                    anterior.Siguiente = actual.Siguiente;

                if (ReferenceEquals(actual, _cola))
                    _cola = anterior;

                actual.Siguiente = null; // libera el enlace para el recolector de basura
                Cantidad--;
                return true;
            }
            anterior = actual;
            actual = actual.Siguiente;
        }
        return false;
    }

    public T? Buscar(Predicate<T> criterio)
    {
        ArgumentNullException.ThrowIfNull(criterio);

        var actual = _cabeza;
        while (actual is not null)
        {
            if (criterio(actual.Dato))
                return actual.Dato;
            actual = actual.Siguiente;
        }
        return default;
    }

    public void Limpiar()
    {
        _cabeza = null;
        _cola = null;
        Cantidad = 0;
    }

    public IEnumerator<T> GetEnumerator()
    {
        var actual = _cabeza;
        while (actual is not null)
        {
            yield return actual.Dato;
            actual = actual.Siguiente;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
