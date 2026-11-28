namespace LogisticaEnvios.Contratos;

/// <summary>
/// Operación registrada en la pila de auditoría (Fase 3) que puede deshacerse.
/// </summary>
public interface IOperacionReversible
{
    /// <summary>Texto para la bitácora de auditoría.</summary>
    string Descripcion { get; }

    /// <summary>Restablece el estado previo a la operación.</summary>
    void Revertir();
}
