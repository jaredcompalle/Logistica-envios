namespace LogisticaEnvios.Estructuras;

/// <summary>
/// Modelo de consumo de memoria principal para los buffers de recepción.
/// Valores estimados para un proceso de 64 bits del CLR (.NET); sirven para comparar
/// ambas estrategias, no son una medición exacta del recolector de basura.
/// No se cuenta el contenido (los paquetes), que es idéntico en las dos variantes.
/// </summary>
public static class ModeloMemoria
{
    /// <summary>Tamaño de una referencia a objeto en 64 bits.</summary>
    public const int BytesReferencia = 8;

    /// <summary>Cabecera de un arreglo: encabezado de objeto (16 bytes) + longitud (8 bytes).</summary>
    public const int BytesCabeceraArreglo = 24;

    /// <summary>
    /// Un NodoEnlazado: encabezado + puntero a tabla de métodos (16 bytes) y dos referencias
    /// (Dato y Siguiente, 16 bytes).
    /// </summary>
    public const int BytesNodoEnlazado = 32;

    /// <summary>Objeto contenedor (buffer): encabezado, referencias y contadores.</summary>
    public const int BytesObjetoContenedor = 40;

    /// <summary>
    /// Buffer estático: el arreglo se reserva completo desde el inicio, esté vacío o lleno.
    /// </summary>
    public static long Estatico(int capacidad) =>
        BytesObjetoContenedor + BytesCabeceraArreglo + (long)capacidad * BytesReferencia;

    /// <summary>Buffer dinámico: un nodo por cada elemento realmente almacenado.</summary>
    public static long Dinamico(int cantidad) =>
        BytesObjetoContenedor + (long)cantidad * BytesNodoEnlazado;
}
