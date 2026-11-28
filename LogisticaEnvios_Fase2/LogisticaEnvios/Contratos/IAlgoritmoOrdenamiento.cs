namespace LogisticaEnvios.Contratos;

/// <summary>
/// Contrato de un algoritmo de ordenamiento interno. Se implementará en la Fase 6
/// (QuickSort) y alimentará el banco de pruebas con 10,000, 50,000 y 100,000 elementos.
/// </summary>
public interface IAlgoritmoOrdenamiento<T>
{
    string Nombre { get; }

    /// <summary>Ordena el arreglo en sitio según el criterio indicado.</summary>
    void Ordenar(T[] datos, Comparison<T> comparar);
}
