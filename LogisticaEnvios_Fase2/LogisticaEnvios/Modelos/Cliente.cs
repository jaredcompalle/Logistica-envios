namespace LogisticaEnvios.Modelos;

/// <summary>Cliente que solicita envíos.</summary>
public sealed class Cliente
{
    public int Id { get; }

    public string Nombre { get; }

    public string Telefono { get; }

    public string Direccion { get; }

    public string CodigoPostal { get; }

    public Cliente(int id, string nombre, string telefono, string direccion, string codigoPostal)
    {
        Id = Validar.IdPositivo(id, "El identificador del cliente");
        Nombre = Validar.NoVacio(nombre, "El nombre del cliente");
        Telefono = Validar.NoVacio(telefono, "El teléfono");
        Direccion = Validar.NoVacio(direccion, "La dirección");
        CodigoPostal = Validar.CodigoPostal(codigoPostal);
    }

    public override string ToString() => $"[{Id}] {Nombre} | CP {CodigoPostal}";
}
