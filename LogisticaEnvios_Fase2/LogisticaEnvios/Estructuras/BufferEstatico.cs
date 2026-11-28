namespace LogisticaEnvios.Estructuras;

/// <summary>
/// Buffer de recepción estático: arreglo circular de capacidad fija.
/// Ventajas: memoria contigua, acceso O(1) sin reservar nodos y sin presión sobre el
/// recolector de basura. Desventaja: reserva toda la capacidad aunque esté casi vacío
/// y rechaza elementos cuando se llena.
/// </summary>
public sealed class BufferEstatico<T> : IBufferRecepcion<T>
{
    private readonly T[] _datos;
    private int _frente;

    public BufferEstatico(int capacidad)
    {
        if (capacidad <= 0)
            throw new ArgumentException("La capacidad debe ser mayor que cero.");
        _datos = new T[capacidad];
    }

    public string Nombre => "Estático (arreglo circular)";

    public int? Capacidad => _datos.Length;

    public int Cantidad { get; private set; }

    public bool EstaVacia => Cantidad == 0;

    public bool EstaLleno => Cantidad == _datos.Length;

    public long MemoriaEstimadaBytes => ModeloMemoria.Estatico(_datos.Length);

    public void Encolar(T elemento)
    {
        if (EstaLleno)
            throw new InvalidOperationException($"Buffer lleno (capacidad {_datos.Length}).");

        int posicionFinal = (_frente + Cantidad) % _datos.Length;
        _datos[posicionFinal] = elemento;
        Cantidad++;
    }

    public T Desencolar()
    {
        if (EstaVacia)
            throw new InvalidOperationException("El buffer está vacío.");

        T dato = _datos[_frente];
        _datos[_frente] = default!; // suelta la referencia para el recolector de basura
        _frente = (_frente + 1) % _datos.Length;
        Cantidad--;
        return dato;
    }

    public T VerFrente()
    {
        if (EstaVacia)
            throw new InvalidOperationException("El buffer está vacío.");
        return _datos[_frente];
    }

    public IEnumerable<T> Recorrer()
    {
        for (int i = 0; i < Cantidad; i++)
            yield return _datos[(_frente + i) % _datos.Length];
    }
}
