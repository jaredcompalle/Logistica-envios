using LogisticaEnvios.Modelos;

namespace LogisticaEnvios.Contratos;

/// <summary>
/// Contrato de la red logística (grafo ponderado dirigido con listas de adyacencia).
/// Fase 2: alta y consulta de nodos/aristas. Fase 5 añade rutas óptimas (<see cref="IRutaOptima"/>).
/// </summary>
public interface IRedLogistica
{
    int CantidadNodos { get; }

    int CantidadAristas { get; }

    /// <summary>Crea y registra un nodo con identificador autogenerado.</summary>
    NodoDistribucion RegistrarNodo(string nombre, TipoNodo tipo);

    /// <summary>Busca un nodo por identificador; null si no existe.</summary>
    NodoDistribucion? BuscarNodo(int id);

    /// <summary>Conecta dos nodos registrados; con <paramref name="bidireccional"/> crea también el tramo inverso.</summary>
    void Conectar(NodoDistribucion origen, NodoDistribucion destino, double distanciaKm, double tiempoMin, bool bidireccional);

    IEnumerable<NodoDistribucion> Recorrer();
}
