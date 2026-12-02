# Distribuciones estadísticas del modelo electoral

## 1. Fundamentación estadística

La simulación electoral utiliza distribuciones de probabilidad para representar la variabilidad en el comportamiento de los agentes, los tiempos de atención y la ocurrencia de eventos externos.

El uso de estas distribuciones permite evitar comportamientos deterministas, considerando que los ciudadanos presentan diferentes tiempos de llegada, niveles de paciencia, preferencias electorales y respuestas ante situaciones extraordinarias.

## 2. Distribuciones de probabilidad utilizadas

| Proceso | Distribución | Parámetros de referencia | Justificación |
|---|---|---|---|
| Llegadas en modo demo | Exponencial | Media de 2.5 minutos | Representa intervalos variables entre llegadas independientes. |
| Llegadas en modo jornada | Categórica y uniforme | Perfil horario y distribución uniforme dentro de cada hora | Permite representar periodos de mayor y menor afluencia electoral. |
| Paciencia del votante | Weibull | Escala = 80 minutos; forma = 2 | Representa diferentes niveles de tolerancia a la espera, con una tasa de riesgo creciente. |
| Verificación de credencial | Lognormal | Mediana = 50 segundos; sigma = 0.4 | Representa tiempos positivos de atención, considerando posibles retrasos durante la verificación. |
| Votación en mampara | Gamma | Forma k = 4; escala theta = 40 segundos | Representa la duración de un proceso compuesto por varias actividades consecutivas. |
| Combatividad del representante | Uniforme | a = 0.1; b = 0.5 | Asigna diferentes probabilidades individuales de protesta a los representantes, sin favorecer un valor específico dentro del intervalo. |
| Instalación de la casilla | Triangular | Mínimo = 25; moda = 40; máximo = 90 minutos | Representa una duración habitual de instalación dentro de límites establecidos. |
| Depósito de boletas | Triangular | Mínimo = 15; moda = 30; máximo = 60 segundos | Representa la variabilidad de un proceso breve con tiempos mínimos y máximos definidos. |
| Recuentos por protesta | Uniforme | Entre 5 y 15 minutos | Permite variar la duración adicional de los recuentos sin favorecer un tiempo específico. |
| Preferencias electorales | Dirichlet y categórica | Concentración = 300 | Genera proporciones electorales cuya suma es igual a uno y permite seleccionar preferencias individuales. |
| Proporción individual de un partido | Beta (marginal de Dirichlet) | Alpha = 300p; beta = 300(1-p) | Permite analizar la variabilidad de la proporción electoral de un partido de manera individual. |
| Número de Minions | Poisson | Media = 8; mínimo de 3 | Representa cantidades discretas y variables de participantes en el evento extraordinario. |
| Ocurrencia de lluvia | Bernoulli | Probabilidad por hora de 5% antes de las 15:00 y 30% posteriormente | Determina probabilísticamente si comienza un evento de lluvia. |
| Duración de lluvia | Exponencial y uniforme | Media de 45 minutos para lluvia aleatoria; entre 40 y 70 minutos para lluvia forzada | Representa duraciones variables según el tipo de evento. |
| Escrutinio | Normal truncada y triangular | Tiempo inicial: media = 10, sigma = 3, mínimo = 3 minutos. Tiempo por boleta: 2, 4 y 10 segundos. | Representa actividades de conteo con tiempos variables, evitando duraciones iniciales demasiado pequeñas. |
| Firma del acta | Triangular | Mínimo = 10; moda = 15; máximo = 25 minutos | Representa el tiempo necesario para completar y firmar la documentación electoral. |
| Traslado del CAE | Lognormal | Mediana = 20 minutos; sigma = 0.4 | Representa tiempos positivos de traslado y la posibilidad de retrasos. |

## 3. Interpretación de los parámetros

### 3.1 Llegadas de votantes

En el modo demostración, los intervalos entre llegadas se generan mediante una distribución exponencial.

Para un intervalo promedio de 2.5 minutos:

Lambda = 1 / 2.5 = 0.4 llegadas por minuto.

Esto equivale a una tasa esperada de 24 llegadas por hora.

En el modo jornada, la tasa de llegada varía según el perfil horario, permitiendo representar periodos de mayor afluencia.

### 3.2 Tiempos de atención

La distribución lognormal utilizada para verificar credenciales representa tiempos de servicio asimétricos, donde algunos casos requieren más tiempo que otros.

Para la votación en mampara, la distribución Gamma tiene un tiempo esperado de:

E[X] = k × theta

E[X] = 4 × 40 = 160 segundos.

Por lo tanto, el tiempo base esperado de votación es de aproximadamente 2.67 minutos, antes de considerar ajustes individuales.

### 3.3 Paciencia y abandono

La distribución Weibull permite asignar distintos niveles de paciencia a los votantes.

El abandono no depende exclusivamente de esta distribución, sino también de las reglas de comportamiento del agente, el estrés acumulado, las condiciones de espera y los eventos externos.

Esto permite representar decisiones individuales en lugar de establecer un tiempo de abandono idéntico para todos los ciudadanos.

### 3.4 Preferencias electorales

La distribución Dirichlet permite generar conjuntos de probabilidades electorales cuya suma es igual a uno.

Posteriormente, cada votante selecciona una preferencia mediante una distribución categórica.

Este procedimiento permite obtener resultados diferentes entre ejecuciones, conservando una tendencia electoral de referencia.

### 3.5 Eventos extraordinarios

Los eventos extraordinarios introducen perturbaciones en el funcionamiento habitual de la casilla.

La lluvia puede modificar el estrés, los tiempos de atención y la permanencia de los ciudadanos en la fila.

El ataque de Minions representa un escenario ficticio de interrupción, mientras que el tornado permite analizar la respuesta de los agentes ante condiciones extremas.

Estos eventos permiten evaluar la capacidad de adaptación del sistema y las consecuencias de las interrupciones sobre la participación electoral.

### 3.6 Funciones de densidad de probabilidad

Como complemento al análisis estadístico del modelo, se desarrolló el archivo `densidades.py`, cuyo objetivo es visualizar el comportamiento de cuatro distribuciones continuas relacionadas con los procesos de la simulación.

Para cada distribución se generaron 1,000 muestras independientes utilizando la semilla 3. Posteriormente, se construyeron histogramas normalizados y se compararon visualmente con sus respectivas funciones de densidad teórica.

#### Distribución uniforme

Se utiliza para representar la combatividad de los representantes de partido. Los valores se encuentran entre 0.1 y 0.5, con la misma densidad de probabilidad dentro de este intervalo.

Su media teórica es:

E[X] = (a + b) / 2 = (0.1 + 0.5) / 2 = 0.30.

Esta distribución permite representar representantes con diferentes probabilidades de presentar protestas durante el escrutinio.

#### Distribución normal

Se utiliza como distribución base para representar el tiempo inicial del escrutinio, con una media de 10 minutos y una desviación estándar de 3 minutos.

La mayor concentración de valores se encuentra alrededor de la media, mientras que los tiempos considerablemente menores o mayores presentan una menor densidad.

En el modelo electoral se establece un límite inferior de tres minutos. Para la visualización estadística se presenta la distribución normal original, antes de aplicar dicha restricción.

#### Distribución Gamma

Se utiliza para representar el tiempo base de votación en mampara, considerando un parámetro de forma k = 4 y un parámetro de escala theta = 40 segundos.

Su media teórica es:

E[X] = k × theta = 4 × 40 = 160 segundos.

La distribución presenta una asimetría hacia la derecha, lo que permite representar ciudadanos que requieren más tiempo para completar su votación.

#### Distribución Beta

La distribución Beta permite analizar individualmente una de las proporciones generadas mediante la distribución Dirichlet.

Para la elección presidencial se seleccionó el Partido del Taco (PTA), cuya proporción base es p = 0.38. Considerando una concentración de 300, los parámetros se calcularon de la siguiente manera:

Alpha = 300 × 0.38 = 114.

Beta = 300 × (1 - 0.38) = 186.

Su media teórica es:

E[X] = Alpha / (Alpha + Beta) = 114 / 300 = 0.38.

Esta distribución permite representar la variabilidad de la proporción electoral del partido alrededor de su valor de referencia, manteniendo los resultados dentro del intervalo de cero a uno.

La distribución Beta se utiliza únicamente como herramienta de análisis estadístico. La generación de proporciones electorales dentro del modelo continúa realizándose mediante la distribución Dirichlet.

## 4. Relación con los datos oficiales del INE

Para establecer una referencia real se utilizaron los resultados de la casilla Contigua 4, sección electoral 2524, distrito electoral federal 16 de Jalisco, correspondientes a las elecciones presidenciales de 2024.

| Indicador | Valor oficial o calculado |
|---|---:|
| Lista nominal | 694 ciudadanos |
| Votos emitidos | 397 |
| Participación electoral | 57.20% |
| Abstención electoral | 42.80% |

Estos valores permiten establecer una referencia histórica para comparar los resultados obtenidos mediante la simulación.

Sin embargo, los datos oficiales consultados no incluyen tiempos individuales de atención, paciencia, espera, traslado o votación. Por lo tanto, los parámetros de las distribuciones representan supuestos de modelado y no mediciones oficiales del INE.

## 5. Reproducibilidad y experimentación

El modelo utiliza semillas aleatorias para permitir la reproducción de escenarios bajo las mismas condiciones iniciales.

La ejecución de múltiples simulaciones con diferentes semillas permite analizar la variabilidad de los resultados y comparar indicadores como:

- Cantidad de votantes atendidos.
- Longitud máxima de la fila.
- Tiempo promedio de espera.
- Porcentaje de participación.
- Efecto de los eventos extraordinarios.

La comparación de estos indicadores permite evaluar el comportamiento del sistema bajo diferentes condiciones de demanda y disponibilidad de recursos.

### 5.1 Generación de funciones de densidad

Para generar los histogramas y las curvas teóricas,
ejecutar desde la raíz del repositorio:

```bash
python densidades.py
```

El programa genera el archivo:

- `graficas/14_densidades.png`

También muestra en la terminal las medias teóricas y
muestrales de las cuatro distribuciones analizadas.

Este procedimiento es independiente de la ejecución
del modelo electoral.

## 6. Validación estadística de las distribuciones

Para analizar la consistencia de las distribuciones seleccionadas, se compararon sus medias teóricas con las medias obtenidas a partir de 1,000 muestras generadas mediante el archivo `densidades.py`.

### 6.1 Resultados obtenidos

| Distribución | Media teórica | Media muestral | Error relativo |
|---|---:|---:|---:|
| Uniforme | 0.3000 | 0.2986 | 0.47% |
| Normal | 10.0000 | 10.0874 | 0.87% |
| Gamma | 160.0000 | 159.5202 | 0.30% |
| Beta | 0.3800 | 0.3795 | 0.13% |

El error relativo se calculó dividiendo la diferencia absoluta entre la media muestral y la media teórica entre el valor de la media teórica, multiplicando el resultado por 100.

En las cuatro distribuciones se obtuvo un error relativo inferior al 1%, lo que muestra que las medias muestrales se aproximan a los valores teóricos esperados.

### 6.2 Comparación gráfica

![Distribuciones de probabilidad del modelo electoral](../graficas/14_densidades.png)

*Figura 14. Comparación entre histogramas de 1,000 muestras y funciones de densidad teórica. Elaboración propia.*

En la distribución uniforme se observa una densidad aproximadamente constante dentro del intervalo establecido. La distribución normal presenta una concentración de valores alrededor de los 10 minutos, mientras que la distribución Gamma muestra una asimetría hacia la derecha, característica de los tiempos de servicio positivos.

Por su parte, la distribución Beta presenta una concentración alrededor de 0.38, correspondiente a la proporción electoral base del Partido del Taco en la elección presidencial.

### 6.3 Interpretación y limitaciones

Los resultados muestran consistencia entre las muestras generadas y el comportamiento teórico de las distribuciones seleccionadas.

Sin embargo, esta comparación no constituye una validación empírica de los parámetros frente a observaciones electorales reales, debido a que los datos consultados del INE no incluyen mediciones individuales de los tiempos y comportamientos analizados.

Las muestras se generaron de manera independiente del modelo electoral, utilizando un generador aleatorio con semilla fija. Por lo tanto, este análisis no modifica el comportamiento de los agentes, las semillas de simulación ni los resultados previamente utilizados para la visualización en Unity.

La validación del comportamiento general de la casilla se complementa mediante los experimentos realizados con diferentes cantidades de votantes, intervalos de llegada, número de mamparas y condiciones de eventos externos.

## 7. Referencias

- Instituto Nacional Electoral. Sistema de Consulta de la Estadística de las Elecciones. https://sicee.ine.mx/
- Python Software Foundation. Random: Generate pseudo-random numbers. https://docs.python.org/3/library/random.html
- NIST/SEMATECH. e-Handbook of Statistical Methods. https://www.itl.nist.gov/div898/handbook/
- Ross, S. M. Introduction to Probability Models. Academic Press.
- Law, A. M. Simulation Modeling and Analysis. McGraw-Hill.

Las referencias estadísticas sustentan la selección conceptual de las distribuciones. Los parámetros numéricos específicos corresponden a las decisiones de modelado del proyecto.