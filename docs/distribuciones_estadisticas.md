# Distribuciones estadísticas del modelo electoral

## 1. Fundamentación estadística

La simulación electoral utiliza distribuciones de probabilidad para representar la variabilidad en el comportamiento de los agentes, los tiempos de atención y la ocurrencia de eventos externos.

El uso de estas distribuciones permite evitar comportamientos deterministas, considerando que los ciudadanos presentan diferentes tiempos de llegada, niveles de paciencia, preferencias electorales y respuestas ante situaciones extraordinarias.

## 2. Distribuciones de probabilidad utilizadas

| Proceso | Distribución | Parámetros de referencia | Justificación |
|---|---|---|---|
| Llegadas en modo demo | Exponencial | Media de 2.5 minutos | Representa intervalos variables entre llegadas independientes. Permite que algunos ciudadanos lleguen consecutivamente y otros después de periodos más largos. |
| Llegadas en modo jornada | Categórica y uniforme | Perfil horario y distribución uniforme dentro de cada hora | La afluencia electoral no es constante durante el día. El perfil horario representa periodos de mayor y menor demanda, mientras que la distribución uniforme permite variar el instante exacto de llegada. |
| Paciencia del votante | Weibull | Escala de referencia de 80 minutos y forma de 2 | Permite representar diferentes niveles de tolerancia a la espera. Un parámetro de forma mayor que uno produce una tasa de riesgo creciente, adecuada para representar una mayor posibilidad de perder la paciencia conforme transcurre el tiempo. |
| Verificación de credencial | Lognormal | Mediana de 50 segundos y sigma de 0.4 | Los tiempos de atención son positivos y generalmente cortos, aunque pueden existir casos que requieran verificaciones adicionales. La distribución permite representar estos retrasos mediante una cola hacia la derecha. |
| Votación en mampara | Gamma | Forma k = 4 y escala theta = 40 segundos | La votación comprende varias actividades consecutivas, como revisar las boletas, seleccionar candidaturas y marcar las preferencias. La distribución Gamma permite representar tiempos positivos y variables. |
| Depósito de boletas, instalación y recuentos | Triangular | Mínimo, moda y máximo según el proceso | Es adecuada cuando no se dispone de suficientes observaciones históricas, pero pueden establecerse límites razonables y una duración típica. |
| Preferencias electorales | Dirichlet y categórica | Concentración de 300 | La distribución Dirichlet genera proporciones que suman uno y permite introducir variaciones alrededor de una tendencia electoral. La distribución categórica permite seleccionar la preferencia individual de cada votante. |
| Número de Minions | Poisson | Media de referencia de 8 y mínimo de 3 | La distribución Poisson representa cantidades discretas de individuos. El límite inferior garantiza una cantidad mínima de participantes durante el evento extraordinario. |
| Ocurrencia y duración de lluvia | Bernoulli y exponencial | Probabilidad por hora de 5% antes de las 15:00 y 30% posteriormente. Duración media de 45 minutos | Bernoulli permite determinar si comienza o no un evento de lluvia. La distribución exponencial representa duraciones positivas y variables sin establecer un tiempo fijo de finalización. |
| Escrutinio | Normal truncada y triangular | Tiempo inicial con media de 10 minutos, desviación de 3 minutos y mínimo de 3 minutos. Tiempo por boleta de 2, 4 y 10 segundos | La normal truncada representa actividades iniciales alrededor de una duración promedio, evitando tiempos negativos o demasiado pequeños. La triangular permite incorporar diferencias en la revisión y clasificación de cada boleta. |
| Traslado del CAE | Lognormal | Mediana de 20 minutos y sigma de 0.4 | Los tiempos de traslado son positivos y pueden aumentar debido a condiciones externas, como tráfico, clima o dificultades durante el recorrido. |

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

## 6. Validación de parámetros

Los parámetros presentados corresponden a los valores de referencia establecidos para la versión final del proyecto.

En la versión anterior del código, el intervalo base de llegada era de 1.5 minutos y la escala de paciencia era de 50 minutos. Estos parámetros deberán verificarse nuevamente cuando se complete la integración del modelo definitivo.

La validación experimental permitirá determinar si los parámetros seleccionados producen comportamientos razonables y resultados consistentes con los objetivos de la simulación.

## 7. Referencias

- Instituto Nacional Electoral. Sistema de Consulta de la Estadística de las Elecciones. https://sicee.ine.mx/
- Python Software Foundation. Random: Generate pseudo-random numbers. https://docs.python.org/3/library/random.html
- NIST/SEMATECH. e-Handbook of Statistical Methods. https://www.itl.nist.gov/div898/handbook/
- Ross, S. M. Introduction to Probability Models. Academic Press.
- Law, A. M. Simulation Modeling and Analysis. McGraw-Hill.

Las referencias estadísticas sustentan la selección conceptual de las distribuciones. Los parámetros numéricos específicos corresponden a las decisiones de modelado del proyecto.