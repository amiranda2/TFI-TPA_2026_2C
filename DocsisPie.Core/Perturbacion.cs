namespace DocsisPie.Core;

/// <summary>
/// Perturbación: caída de la capacidad del canal de subida.
/// </summary>
public static class Perturbacion
{
    /// <summary>¿Está la perturbación activa? (dura desde "Iniciar perturbación" hasta "Detener perturbación")</summary>
    public static bool Activa(double t) => Parametros.PertOn;

    /// <summary>Capacidad del canal en el instante t [bytes/s]. Sin pulso: infinita (no limita).</summary>
    public static double Capacidad(double t, double msr) =>
        Activa(t) ? msr * Parametros.PertFactor : double.PositiveInfinity;
}
