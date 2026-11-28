namespace LogisticaEnvios.Estructuras;

/// <summary>
/// Contrato de una lista enlazada simple. Es la base de las listas de adyacencia,
/// la flota vehicular y los paquetes de un pedido.
/// </summary>
public interface IListaEnlazada<T> : IEnumerable<T>
{
    /// <summary>Número de elementos almacenados.</summary>
    int Cantidad { get; }

    /// <summary>Indica si la lista no tiene elementos.</summary>
    bool EstaVacia { get; }

    /// <summary>Inserta al inicio. Complejidad O(1).</summary>
    void AgregarAlInicio(T dato);

    /// <summary>Inserta al final. Complejidad O(1) (se conserva referencia a la cola).</summary>
    void AgregarAlFinal(T dato);

    /// <summary>Elimina el primer elemento que cumpla el criterio. Complejidad O(n).</summary>
    /// <returns>true si se eliminó algún elemento.</returns>
    bool Eliminar(Predicate<T> criterio);

    /// <summary>Devuelve el primer elemento que cumpla el criterio, o default si no existe. O(n).</summary>
    T? Buscar(Predicate<T> criterio);

    /// <summary>Vacía la lista.</summary>
    void Limpiar();
}
