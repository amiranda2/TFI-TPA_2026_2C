# DocsisPie (C#)

Simulación del lazo de control DOCSIS-PIE (RFC 8034) para Teoría de Control — UTN FRBA.

## El lazo

```
                                              perturbación
                                             (caída del canal)
                                                    │
 target ──►(+)──e──► Controlador ──p──► Actuador ──►│ Proceso │──► retardo real ──► TCP
            ▲−          (PI)                          (cola)              │
            │                                                             │
            └─────────── retardo estimado ◄──── Sensor ◄──────────────────┘
```

## Proyectos

- **DocsisPie.Core**: la lógica del lazo (Sensor, Controlador, Actuador, Proceso, Perturbacion, Sim, Parametros, Config).
- **DocsisPie.Consola**: corre la simulación e imprime los resultados en texto.
- **DocsisPie.App**: ventana con los gráficos y el panel de control. Usa ScottPlot.

## Gráficos de la App

| Izquierda | Derecha |
|---|---|
| Retardo de cola (estimado) y referencia (target) | Aporte integral a la probabilidad (Ki) |
| Señal de error e = retardo − target | Aporte proporcional a la probabilidad (Kp) |
| Probabilidad de descarte | Perturbación: retardo agregado por la caída del canal |

El gráfico de la cola y la casilla DOCSIS-PIE están ocultos (`MostrarCola` y `MostrarCasillaPie` en `Monitor.cs`).

## Perturbación

Caída de la capacidad del canal de subida: un pulso rectangular que limita la salida de la cola a **MSR × factor**.

- Se dispara al tildar la casilla **Perturbación**, dura lo que indique el slider **Duración** (10 s por defecto) y después la casilla se destilda sola.
- **Factor** (0,2 por defecto) fija la capacidad del canal durante el pulso.
- Durante el pulso, la salida de la cola queda limitada por el menor entre el Peak Rate, el MSR y la capacidad del canal, y el RTT que ve TCP usa esa velocidad real.
- Entra en el Proceso (la planta): no modifica el Controlador, el Actuador ni el Sensor.

## Cómo correrlo

Abrir `DocsisPie.sln` en Visual Studio 2022 y ejecutar con F5 (arranca DocsisPie.App), o desde la terminal:

```
dotnet run --project DocsisPie.App
```

Requiere .NET 7 SDK.
