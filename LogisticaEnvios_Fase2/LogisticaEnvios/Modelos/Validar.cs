namespace LogisticaEnvios.Modelos;

/// <summary>Validaciones de entrada compartidas por los modelos (mensajes en español para la interfaz).</summary>
internal static class Validar
{
    public static string NoVacio(string? valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException($"{campo} no puede estar vacío.");
        return valor.Trim();
    }

    public static double Positivo(double valor, string campo)
    {
        if (double.IsNaN(valor) || double.IsInfinity(valor) || valor <= 0)
            throw new ArgumentException($"{campo} debe ser un número mayor que cero.");
        return valor;
    }

    public static int IdPositivo(int valor, string campo)
    {
        if (valor <= 0)
            throw new ArgumentException($"{campo} debe ser mayor que cero.");
        return valor;
    }

    public static string CodigoPostal(string? valor)
    {
        string cp = NoVacio(valor, "El código postal");
        if (cp.Length != 5 || !cp.All(char.IsAsciiDigit))
            throw new ArgumentException("El código postal debe tener exactamente 5 dígitos.");
        return cp;
    }
}
