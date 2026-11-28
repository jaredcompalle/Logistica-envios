namespace LogisticaEnvios.Estructuras;

/// <summary>
/// Buffer de recepción dinámico: cola de nodos enlazados sin límite fijo.
/// Ventajas: consume memoria solo por los paquetes presentes y absorbe picos imprevistos.
/// Desventaja: cada elemento paga un nodo adicional (32 bytes) y los nodos quedan dispersos
/// en el montículo.
/// </summary>
public sealed class BufferDinamico<T> : IBufferRecepcion<T>
{
    private readonly ColaEnlazada<T> _cola = new();

    public string Nombre => "Dinámico (nodos enlazados)";

    public int? Capacidad => null;

    public int Cantidad => _cola.Cantidad;

    public bool EstaVacia => _cola.EstaVacia;

    public bool EstaLleno => false;

    public long MemoriaEstimadaBytes => ModeloMemoria.Dinamico(_cola.Cantidad);

    public void Encolar(T elemento) => _cola.Encolar(elemento);

    public T Desencolar() => _cola.Desencolar();

    public T VerFrente() => _cola.VerFrente();

    public IEnumerable<T> Recorrer() => _cola.Recorrer();
}
