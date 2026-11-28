namespace LogisticaEnvios.Modelos;

/// <summary>Ciclo de vida de un paquete.</summary>
public enum EstadoPaquete
{
    Recibido,
    EnAlmacen,
    EnRuta,
    Entregado,
    Devuelto
}
