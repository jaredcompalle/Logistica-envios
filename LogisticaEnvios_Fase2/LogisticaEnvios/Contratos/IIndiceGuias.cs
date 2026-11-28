namespace LogisticaEnvios.Contratos;

/// <summary>
/// Contrato del índice de paquetes por número de guía. Se implementará en la Fase 4 con un
/// ABB (O(log n)) o una tabla hash con resolución de colisiones (O(1) promedio).
/// </summary>
public interface IIndiceGuias<TValor>
{
    int Cantidad { get; }

    /// <summary>Inserta la guía; lanza InvalidOperationException si ya existe.</summary>
    void Insertar(string guia, TValor valor);

    /// <summary>Elimina la guía. Devuelve false si no existía.</summary>
    bool Eliminar(string guia);

    /// <summary>Busca por guía; devuelve default si no existe.</summary>
    TValor? Buscar(string guia);
}
