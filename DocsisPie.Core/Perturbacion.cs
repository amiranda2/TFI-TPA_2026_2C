namespace DocsisPie.Core;

/// <summary>
/// Perturbación: caída de la capacidad del canal de subida.
///
/// Es un pulso rectangular que arranca cuando se tilda la casilla "Perturbación"
/// (el Monitor guarda ese instante en PertInicioS) y dura PertDuracionS. Durante el pulso
/// el canal solo puede sacar MSR × PertFactor. Fuera del pulso el canal no limita
/// (capacidad infinita).
///
///     capacidad
///        ∞  ─────────┐            ┌─────────
///                    │            │
///   MSR×f            └────────────┘
///                  inicio    inicio+duración
///
/// Entra en la PLANTA (Proceso), en la parte que saca bytes de la cola:
/// no toca al Controlador ni al Actuador. El lazo se entera solo porque la cola crece.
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
