namespace LogisticaEnvios.Modelos;

/// <summary>Nivel de servicio del envío; la cola de prioridad (Fase 3) despacha Express primero.</summary>
public enum PrioridadEnvio
{
    Estandar = 0,
    Express = 1
}
