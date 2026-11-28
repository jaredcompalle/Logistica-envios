using LogisticaEnvios.Estructuras;

namespace LogisticaEnvios.Modelos;

/// <summary>
/// Vértice de la red logística: almacén central, centro de acopio o domicilio de entrega.
/// Guarda su lista de adyacencia como lista enlazada de aristas salientes, de modo que la
/// memoria crece solo con las conexiones realmente registradas.
/// </summary>
public sealed class NodoDistribucion
{
    public int Id { get; }

    public string Nombre { get; }

    public TipoNodo Tipo { get; }

    /// <summary>Aristas salientes (lista de adyacencia).</summary>
    public ListaEnlazada<AristaConexion> Aristas { get; } = new();

    public NodoDistribucion(int id, string nombre, TipoNodo tipo)
    {
        Id = Validar.IdPositivo(id, "El identificador del nodo");
        Nombre = Validar.NoVacio(nombre, "El nombre del nodo");
        Tipo = tipo;
    }

    /// <summary>Registra una arista saliente. Rechaza aristas ajenas y destinos duplicados.</summary>
    public void AgregarArista(AristaConexion arista)
    {
        if (arista is null)
            throw new ArgumentException("La arista no puede ser nula.");
        if (!ReferenceEquals(arista.Origen, this))
            throw new ArgumentException("El origen de la arista debe ser este nodo.");
        if (Aristas.Buscar(a => ReferenceEquals(a.Destino, arista.Destino)) is not null)
            throw new InvalidOperationException($"Ya existe una conexión de {Nombre} a {arista.Destino.Nombre}.");

        Aristas.AgregarAlFinal(arista);
    }

    public override string ToString() => $"[{Id}] {Nombre} ({Tipo})";
}
