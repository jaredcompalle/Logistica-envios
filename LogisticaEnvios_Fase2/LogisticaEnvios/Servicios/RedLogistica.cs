using LogisticaEnvios.Contratos;
using LogisticaEnvios.Estructuras;
using LogisticaEnvios.Modelos;

namespace LogisticaEnvios.Servicios;

/// <summary>
/// Red logística como grafo ponderado: lista enlazada de nodos y, dentro de cada nodo,
/// lista enlazada de aristas salientes (lista de adyacencia). Memoria O(V + E).
/// </summary>
public sealed class RedLogistica : IRedLogistica
{
    private readonly ListaEnlazada<NodoDistribucion> _nodos = new();
    private int _siguienteId = 1;

    public int CantidadNodos => _nodos.Cantidad;

    public int CantidadAristas
    {
        get
        {
            int total = 0;
            foreach (var nodo in _nodos)
                total += nodo.Aristas.Cantidad;
            return total;
        }
    }

    public NodoDistribucion RegistrarNodo(string nombre, TipoNodo tipo)
    {
        string limpio = nombre?.Trim() ?? string.Empty;
        if (limpio.Length > 0 &&
            _nodos.Buscar(n => string.Equals(n.Nombre, limpio, StringComparison.OrdinalIgnoreCase)) is not null)
            throw new InvalidOperationException($"Ya existe un nodo llamado \"{limpio}\".");

        var nodo = new NodoDistribucion(_siguienteId, nombre!, tipo);
        _nodos.AgregarAlFinal(nodo);
        _siguienteId++;
        return nodo;
    }

    public NodoDistribucion? BuscarNodo(int id) => _nodos.Buscar(n => n.Id == id);

    public void Conectar(NodoDistribucion origen, NodoDistribucion destino, double distanciaKm, double tiempoMin, bool bidireccional)
    {
        if (origen is null || destino is null)
            throw new ArgumentException("Seleccione un nodo de origen y uno de destino.");
        if (_nodos.Buscar(n => ReferenceEquals(n, origen)) is null ||
            _nodos.Buscar(n => ReferenceEquals(n, destino)) is null)
            throw new InvalidOperationException("Ambos nodos deben estar registrados en la red.");

        // Se construyen y validan los tramos antes de modificar el grafo, para no dejarlo a medias.
        var ida = new AristaConexion(origen, destino, distanciaKm, tiempoMin);
        AristaConexion? vuelta = bidireccional ? new AristaConexion(destino, origen, distanciaKm, tiempoMin) : null;

        if (origen.Aristas.Buscar(a => ReferenceEquals(a.Destino, destino)) is not null)
            throw new InvalidOperationException($"Ya existe una conexión de {origen.Nombre} a {destino.Nombre}.");
        if (vuelta is not null && destino.Aristas.Buscar(a => ReferenceEquals(a.Destino, origen)) is not null)
            throw new InvalidOperationException($"Ya existe una conexión de {destino.Nombre} a {origen.Nombre}.");

        origen.AgregarArista(ida);
        if (vuelta is not null)
            destino.AgregarArista(vuelta);
    }

    public IEnumerable<NodoDistribucion> Recorrer() => _nodos;
}
