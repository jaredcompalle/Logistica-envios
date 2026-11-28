using LogisticaEnvios.Estructuras;

namespace LogisticaEnvios.Modelos;

/// <summary>
/// Pedido de un cliente que agrupa uno o más paquetes (lista enlazada, memoria dinámica).
/// </summary>
public sealed class Pedido
{
    public int Id { get; }

    public Cliente Cliente { get; }

    public DateTime Fecha { get; }

    public EstadoPedido Estado { get; private set; } = EstadoPedido.Creado;

    public ListaEnlazada<Paquete> Paquetes { get; } = new();

    public Pedido(int id, Cliente cliente, DateTime fecha)
    {
        Id = Validar.IdPositivo(id, "El identificador del pedido");
        Cliente = cliente ?? throw new ArgumentException("El pedido requiere un cliente.");
        Fecha = fecha;
    }

    public double PesoTotalKg
    {
        get
        {
            double total = 0;
            foreach (var paquete in Paquetes)
                total += paquete.PesoKg;
            return total;
        }
    }

    /// <summary>Express si al menos un paquete es Express; en otro caso Estándar.</summary>
    public PrioridadEnvio Prioridad
    {
        get
        {
            foreach (var paquete in Paquetes)
                if (paquete.Prioridad == PrioridadEnvio.Express)
                    return PrioridadEnvio.Express;
            return PrioridadEnvio.Estandar;
        }
    }

    public void AgregarPaquete(Paquete paquete)
    {
        if (paquete is null)
            throw new ArgumentException("El paquete no puede ser nulo.");
        if (Estado != EstadoPedido.Creado)
            throw new InvalidOperationException($"No se pueden agregar paquetes a un pedido {Estado}.");
        if (Paquetes.Buscar(p => p.Guia == paquete.Guia) is not null)
            throw new InvalidOperationException($"La guía {paquete.Guia} ya está en el pedido.");

        Paquetes.AgregarAlFinal(paquete);
    }

    public void CambiarEstado(EstadoPedido nuevo)
    {
        if (Estado == EstadoPedido.Completado || Estado == EstadoPedido.Cancelado)
            throw new InvalidOperationException($"El pedido #{Id} ya está cerrado ({Estado}).");
        if (nuevo == EstadoPedido.EnDespacho && Paquetes.EstaVacia)
            throw new InvalidOperationException("No se puede despachar un pedido sin paquetes.");
        Estado = nuevo;
    }

    public override string ToString() =>
        $"#{Id} | {Cliente.Nombre} | {Paquetes.Cantidad} paq. | {PesoTotalKg:0.##} kg | {Prioridad} | {Estado}";
}
