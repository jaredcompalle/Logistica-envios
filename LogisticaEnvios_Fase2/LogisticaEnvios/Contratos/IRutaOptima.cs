using LogisticaEnvios.Estructuras;
using LogisticaEnvios.Modelos;

namespace LogisticaEnvios.Contratos;

/// <summary>
/// Contrato del cálculo de ruta óptima. Se implementará en la Fase 5 con Dijkstra
/// (Integrante A) y la reconstrucción recursiva del camino (Integrante B).
/// </summary>
public interface IRutaOptima
{
    /// <summary>
    /// Calcula el camino de menor distancia entre dos nodos.
    /// </summary>
    /// <param name="distanciaTotalKm">Distancia acumulada del camino; infinito si no hay ruta.</param>
    /// <returns>Nodos del camino en orden de recorrido; lista vacía si el destino es inalcanzable.</returns>
    IListaEnlazada<NodoDistribucion> CalcularRuta(NodoDistribucion origen, NodoDistribucion destino, out double distanciaTotalKm);
}
