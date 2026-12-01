# Datos oficiales del INE para la simulación electoral

## 1. Fuente de información

Para incrementar el realismo de la simulación multiagente, se utilizaron datos oficiales del Instituto Nacional Electoral (INE), correspondientes al Proceso Electoral Federal 2023-2024.

Los datos fueron consultados mediante el Sistema de Consulta de la Estadística de las Elecciones (SICEE).

Fuente: https://sicee.ine.mx/

## 2. Identificación de la casilla electoral

| Parámetro | Valor |
|---|---|
| Fecha de elección | 2 de junio de 2024 |
| Entidad federativa | Jalisco |
| Municipio | San Pedro Tlaquepaque |
| Distrito electoral federal | 16 |
| Sección electoral | 2524 |
| Tipo de casilla | Contigua 4 (C04) |
| Ubicación de referencia | CONALEP Tlaquepaque |
| Elección consultada | Presidencia de la República |
| Lista nominal | 694 ciudadanos |
| Total de votos emitidos | 397 |
| Participación electoral | 57.20% |
| Abstención electoral | 42.80% |
| Estatus del acta | Recuento (Para recuento-SRA) |

## 3. Participación electoral

La participación electoral se calculó dividiendo el total de votos emitidos entre la lista nominal y multiplicando el resultado por 100.

Participación electoral = (397 / 694) × 100 = 57.20%

La diferencia entre la lista nominal y los votos emitidos corresponde a 297 ciudadanos, equivalente al 42.80% de abstención.

## 4. Resultados electorales de la casilla C04

| Partido político o combinación | Votos |
|---|---:|
| PAN | 113 |
| PRI | 33 |
| PRD | 4 |
| PVEM | 11 |
| PT | 10 |
| Movimiento Ciudadano | 66 |
| Morena | 126 |
| PAN + PRI + PRD | 6 |
| PAN + PRI | 2 |
| PAN + PRD | 1 |
| PRI + PRD | 0 |
| PVEM + PT + Morena | 14 |
| PVEM + PT | 0 |
| PVEM + Morena | 1 |
| PT + Morena | 0 |
| Otros votos no desglosados en la consulta disponible | 10 |
| Total | 397 |

## 5. Resultados agrupados por candidatura

| Candidatura o coalición | Votos | Porcentaje |
|---|---:|---:|
| Morena, PT y PVEM | 162 | 40.81% |
| PAN, PRI y PRD | 159 | 40.05% |
| Movimiento Ciudadano | 66 | 16.62% |
| Otros votos no desglosados | 10 | 2.52% |
| Total | 397 | 100% |

## 6. Comparación con la sección electoral 2524

Como referencia adicional, se consultaron los resultados generales de la sección electoral 2524.

| Indicador | Valor |
|---|---:|
| Total de votos | 2,890 |
| Participación electoral | 59.48% |
| Votos nulos | 51 |
| Porcentaje de votos nulos | 1.76% |
| Votos de candidaturas no registradas | 5 |
| Porcentaje de candidaturas no registradas | 0.17% |

Estos valores corresponden a toda la sección electoral y no exclusivamente a la casilla C04.

## 7. Aplicación de los datos en la simulación

Los datos oficiales permiten establecer parámetros de referencia para la configuración y evaluación del modelo multiagente.

- Establecer una lista nominal de 694 ciudadanos.
- Utilizar una participación electoral de referencia del 57.20%.
- Considerar 397 votos emitidos como referencia histórica para el escenario de jornada completa.
- Utilizar los resultados electorales como referencia para calibrar las preferencias de los votantes.
- Comparar los resultados simulados con los valores históricos de la casilla.

La simulación conserva partidos políticos ficticios para representar el comportamiento electoral sin favorecer a actores políticos reales.

Los resultados históricos funcionan como parámetros de referencia y no como resultados obligatorios de cada ejecución. La naturaleza estocástica del modelo y los eventos extraordinarios pueden modificar la participación y los resultados finales.

## 8. Limitaciones de los datos

La información consultada no proporciona un desglose específico de participación por edad, género o condición de prioridad para la casilla C04.

Por lo tanto, las distribuciones demográficas utilizadas en el modelo deben identificarse como supuestos de simulación y no como datos oficiales de esta casilla.

Tampoco se dispone de registros individuales de tiempos de llegada, verificación de credenciales, espera, votación o abandono. Estos comportamientos se representan mediante distribuciones probabilísticas justificadas de acuerdo con las características del proceso electoral.

Los resultados consultados corresponden a la elección presidencial. No deben interpretarse como resultados históricos de las otras cinco elecciones representadas en la simulación.

## 9. Referencias

Instituto Nacional Electoral (INE). Sistema de Consulta de la Estadística de las Elecciones (SICEE). Proceso Electoral Federal 2023-2024.

https://sicee.ine.mx/

Consulta: Jalisco, Distrito Electoral Federal 16, sección 2524, casilla Contigua 4.


