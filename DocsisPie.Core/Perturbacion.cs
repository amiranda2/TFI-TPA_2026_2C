namespace DocsisPie.Core;

/// <summary>
/// Perturbación: caída de la capacidad del canal de subida.
/// </summary>
public static class Perturbacion
{
    /// <summary>¿Está el pulso activo en el instante t [s]?</summary>
    public static bool Activa(double t) =>
        Parametros.PertOn &&
        t >= Parametros.PertInicioS &&
        t < Parametros.PertInicioS + Parametros.PertDuracionS;

    /// <summary>Capacidad del canal en el instante t [bytes/s]. Sin pulso: infinita (no limita).</summary>
    public static double Capacidad(double t, double msr) =>
        Activa(t) ? msr * Parametros.PertFactor : double.PositiveInfinity;
}
