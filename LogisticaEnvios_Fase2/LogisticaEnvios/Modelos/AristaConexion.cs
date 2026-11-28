namespace LogisticaEnvios.Modelos;

/// <summary>
/// Arista dirigida y ponderada entre dos nodos de distribución (tramo vial).
/// Es inmutable: una vez creada no cambian sus extremos ni su peso.
/// El peso que usará Dijkstra en la Fase 5 es <see cref="DistanciaKm"/>.
/// </summary>
public sealed class AristaConexion
{
    public NodoDistribucion Origen { get; }

    public NodoDistribucion Destino { get; }

    public double DistanciaKm { get; }

    public double TiempoMin { get; }

    public AristaConexion(NodoDistribucion origen, NodoDistribucion destino, double distanciaKm, double tiempoMin)
    {
        if (origen is null || destino is null)
            throw new ArgumentException("La conexión requiere un nodo de origen y uno de destino.");
        if (ReferenceEquals(origen, destino))
            throw new ArgumentException("Un nodo no puede conectarse consigo mismo.");

        Origen = origen;
        Destino = destino;
        DistanciaKm = Validar.Positivo(distanciaKm, "La distancia");
        TiempoMin = Validar.Positivo(tiempoMin, "El tiempo");
    }

    public override string ToString() =>
        $"{Origen.Nombre} → {Destino.Nombre} | {DistanciaKm:0.##} km | {TiempoMin:0.##} min";
}
