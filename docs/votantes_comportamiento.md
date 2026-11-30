# Persona 5: comportamiento de los votantes y conexión con Python

## Qué hace
Unity reproduce los eventos que genera `modelo_electoral.py` (Mesa) en `eventos_unity.json`.
Cada votante camina con NavMesh, hace fila (se detiene si el de adelante está muy cerca),
pasa a verificar, espera mampara, vota, deposita en la urna y sale. Su estado se ve con una
bolita de color sobre la cabeza; el suéter se pone rojo solo si se va sin votar.

## Archivos
| Archivo | Qué es |
|---|---|
| `Assets/Scripts/votantes_comportamiento/ReproductorEventos.cs` | Lee los eventos en el tiempo del reloj y da las órdenes. Va en el objeto `Reproductor`. |
| `Assets/Scripts/votantes_comportamiento/AgenteVotante.cs` | Movimiento, fila y bolita de estado. Se agrega solo a cada votante. |
| `Assets/Scripts/votantes_comportamiento/EstadoVotante.cs` | Estados y colores de la leyenda. |
| `Assets/Datos/eventos_unity_demo_seed3.json` | Eventos del modo demo, semilla 3, con "Espera mampara" y "Urna". |

## Cambio en `modelo_electoral.py`
Dos líneas que solo agregan eventos para Unity (no usan números aleatorios, los resultados no cambian):
- En `Votante.actuar`, rama `LlegaMampara`: evento `Espera mampara`.
- En `fin_mampara`: evento `Urna`.

## Teclas
Espacio pausa · 1 a 5 velocidad (0.25, 0.5, 1, 2, 5 min/s) · T saltar tiempos muertos · L leyenda.
C y V son de la cámara (Persona 4).

## Para la Persona 4 (efectos de lluvia, tornado, ataque)
```csharp
ReproductorEventos.EventoGeneral += e => { if (e.tipo == "Lluvia") { /* activar partículas */ } };
```
