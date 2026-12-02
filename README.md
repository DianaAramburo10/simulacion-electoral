# Simulación multiagente del proceso electoral

## Estructura del proyecto

| Archivo o carpeta | Descripción |
|---|---|
| `modelo_electoral.py` | Modelo principal de la simulación y comportamiento de los agentes. |
| `graficas_electorales.py` | Generación de gráficas e indicadores de la jornada electoral. |
| `experimentos.py` | Evaluación del modelo bajo diferentes escenarios experimentales. |
| `series_tiempo.py` | Análisis de series temporales y métodos de pronóstico electoral. |
| `densidades.py` | Generación de histogramas y funciones de densidad de probabilidad. |
| `requirements.txt` | Dependencias necesarias para ejecutar el proyecto. |
| `README.md` | Documentación general del proyecto. |
| `.gitignore` | Archivos y carpetas excluidos del repositorio. |
| `docs/` | Documentación técnica del modelo electoral. |
| `graficas/` | Gráficas del análisis electoral y estadístico. |
| `experimentos_resultados/` | Resultados individuales y comparativos de los experimentos. |
| `Unity/` | Proyecto de visualización tridimensional de la simulación. |

## Instalación y ejecución

### 1. Clonar el repositorio

Copiar la URL del repositorio desde GitHub y ejecutar en la terminal:

    git clone URL_DEL_REPOSITORIO
    cd simulacion-electoral

### 2. Crear un entorno virtual

    python3 -m venv .venv

### 3. Activar el entorno virtual

**macOS y Linux:**

    source .venv/bin/activate

**Windows (PowerShell):**

    .venv\Scripts\Activate.ps1

### 4. Instalar las dependencias

    pip install -r requirements.txt

### 5. Ejecutar la simulación

**Modo demostración:**

    python modelo_electoral.py --modo demo --seed 3

**Modo jornada electoral completa:**

    python modelo_electoral.py --modo jornada --seed 3

## Modos de simulación

| Característica | Demo | Jornada |
|---|---|---|
| Población | 80 votantes | Lista nominal de 694 ciudadanos |
| Verificadores | 3 | 3 |
| Mamparas | 3 | 3 |
| Eventos extraordinarios | Programados | Probabilísticos |
| Inicio | 07:30 | 07:30 |
| Cierre | 18:00 | 18:00 |
| Semilla predeterminada | 3 | 3 |

La semilla permite reproducir los resultados de la simulación bajo las mismas condiciones.

## Archivos generados

Al ejecutar la simulación se generan automáticamente los siguientes archivos:
- **eventos_unity.json:** registro de los eventos ocurridos durante la simulación.
- **metricas_mesa.csv:** registro de las métricas recopiladas mediante DataCollector.


## Consideraciones importantes

- No subir la carpeta .venv.
- No subir archivos temporales ni resultados de ejecuciones
  provisionales. Se permite incluir las gráficas y los resultados
  experimentales definitivos utilizados como evidencia del proyecto.
- Actualizar requirements.txt si se agregan nuevas dependencias.
- Probar el funcionamiento del código antes de subir cambios.
- Documentar las nuevas funcionalidades.
- Evitar modificar directamente la rama main.

## Visualización y análisis de la simulación

El archivo `graficas_electorales.py` permite visualizar el comportamiento de los agentes, los resultados electorales y las diferentes etapas de la jornada.

Para generar las gráficas, ejecutar:

```bash
python modelo_electoral.py
python graficas_electorales.py
```

Las gráficas se almacenan en la carpeta `graficas/`.

| Archivo | Descripción |
|---|---|
| `01_filas.png` | Evolución de las filas de verificación y mamparas. |
| `02_votantes_atendidos.png` | Número acumulado de ciudadanos que completaron su votación. |
| `03_tiempo_espera.png` | Evolución del tiempo promedio de espera. |
| `04_indicadores.png` | Indicadores generales de la simulación. |
| `05_resultados_elecciones.png` | Distribución de votos en las seis elecciones. |
| `06_ganadores_elecciones.png` | Candidatura ganadora por elección. |
| `07_atendidos_genero.png` | Votantes atendidos por género. |
| `08_atendidos_edad.png` | Votantes atendidos por grupo de edad. |
| `09_participacion.png` | Participación de los ciudadanos simulados. |
| `10_participacion_edad.png` | Porcentaje de participación por grupo de edad. |
| `11_llegadas_por_hora.png` | Distribución de llegadas durante la jornada. |
| `12_duracion_etapas.png` | Duración de las etapas electorales. |
| `13_series_tiempo.png` | Evolución de votos acumulados y comparación de cuatro métodos de pronóstico electoral. |
| `14_densidades.png` | Histogramas y funciones de densidad teórica de las distribuciones Uniforme, Normal, Gamma y Beta. |

### Resultados del modo demostración

En la ejecución utilizada como evidencia se obtuvieron los siguientes resultados:

| Indicador | Resultado |
|---|---:|
| Ciudadanos simulados | 80 |
| Ciudadanos que emitieron su voto | 65 |
| Ciudadanos que no votaron | 15 |
| Participación simulada | 81.25 % |
| Fila máxima de verificación | 16 personas |
| Tiempo promedio de espera | 8.93 minutos |
| Votos perdidos por el tornado | 15 |
| Votos contabilizados por elección | 50 |
| Eventos registrados en el JSON | 684 |
| Duración total de la jornada | 861.81 minutos |

La cantidad de ciudadanos que emitieron su voto es diferente de la cantidad de votos contabilizados debido a la pérdida de votos provocada por el tornado.

La mayor concentración de llegadas se registró entre las 08:00 y las 08:59, con 25 ciudadanos. Este comportamiento corresponde a la configuración del modo demostración.

### Duración de las etapas electorales

| Etapa | Duración |
|---|---:|
| Instalación | 55.43 minutos |
| Votación | 574.57 minutos |
| Escrutinio | 180.72 minutos |
| Firma del acta | 16.74 minutos |
| Traslado y PREP | 34.35 minutos |
| **Total** | **861.81 minutos** |

## Análisis estadístico y pronósticos electorales

Como complemento al análisis de la simulación multiagente, se incorporaron herramientas estadísticas que permiten estudiar las distribuciones de probabilidad utilizadas en el modelo y analizar la evolución temporal de los votos emitidos durante la jornada electoral.

### Funciones de densidad de probabilidad

El archivo `densidades.py` permite comparar el comportamiento de cuatro distribuciones de probabilidad mediante histogramas normalizados y curvas de densidad teórica.

Para ejecutar el programa:

```bash
python densidades.py
```

Se generan 1,000 muestras por distribución utilizando la semilla 3.

| Distribución | Parámetros | Aplicación |
|---|---|---|
| Uniforme | a = 0.1, b = 0.5 | Combatividad de los representantes de partido. |
| Normal | Media = 10, desviación estándar = 3 | Tiempo inicial del escrutinio. |
| Gamma | Forma = 4, escala = 40 | Tiempo base de votación en mampara. |
| Beta | Alpha = 114, beta = 186 | Proporción electoral del PTA como marginal de la distribución Dirichlet. |

#### Resultados obtenidos

| Distribución | Media teórica | Media muestral | Error relativo |
|---|---:|---:|---:|
| Uniforme | 0.3000 | 0.2986 | 0.47 % |
| Normal | 10.0000 | 10.0874 | 0.87 % |
| Gamma | 160.0000 | 159.5202 | 0.30 % |
| Beta | 0.3800 | 0.3795 | 0.13 % |

Las cuatro distribuciones presentan diferencias relativas inferiores al 1 % entre sus medias teóricas y muestrales.

![Distribuciones de probabilidad](graficas/14_densidades.png)

Las muestras se generan de manera independiente del modelo electoral, por lo que este análisis no modifica el comportamiento de los agentes ni los resultados de las simulaciones utilizadas en Unity.

La distribución Normal representa la distribución base antes de aplicar el límite inferior de tres minutos establecido en el modelo. Asimismo, la distribución Beta se utiliza como herramienta de análisis de la distribución Dirichlet y no como un proceso aleatorio adicional dentro de la simulación.

Estos resultados muestran consistencia entre las muestras y sus distribuciones teóricas, pero no constituyen una validación empírica de los parámetros frente a datos electorales reales.

Para consultar la justificación completa de las distribuciones utilizadas, revisar [Distribuciones estadísticas](docs/distribuciones_estadisticas.md).

### Series de tiempo y métodos de pronóstico

El archivo `series_tiempo.py` analiza la evolución de los votos acumulados de los dos partidos individuales con mayor cantidad de votos emitidos en la elección presidencial.

Los votos se agrupan en intervalos de 15 minutos utilizando el tiempo de salida de cada votante como aproximación al momento de emisión de su voto.

Se implementaron cuatro métodos de pronóstico:

| Método | Descripción |
|---|---|
| Tendencia | Estima el siguiente valor considerando la diferencia entre los dos periodos anteriores. |
| Promedio simple | Utiliza el promedio de todos los valores observados anteriormente. |
| Promedio móvil | Utiliza el promedio de los últimos tres periodos. |
| Suavización exponencial | Asigna mayor importancia a las observaciones recientes mediante un factor de suavización de 0.3. |

Para comparar el desempeño de los métodos se utiliza el error absoluto medio (MAE). Un valor menor indica una mayor cercanía entre los valores pronosticados y los observados en la simulación.

Todos los métodos se evalúan sobre los mismos periodos para mantener condiciones comparables.

#### Ejecución

Primero se debe ejecutar una versión del modelo electoral que incluya la columna `Partido_presidencia` en el archivo `votantes.csv`.

```bash
python modelo_electoral.py --modo demo --seed 3
python series_tiempo.py --modo demo
python series_tiempo.py --modo jornada
```

El programa requiere los siguientes archivos:

- `votantes.csv`: información individual de los votantes, incluyendo el partido seleccionado en Presidencia y su tiempo de salida.
- `votantes_demo_seed3.csv`
- `votantes_jornada_seed3.csv`
- `Unity/SimulacionElectoral/Assets/Datos/eventos_unity_demo_seed3.json`
- `Unity/SimulacionElectoral/Assets/Datos/eventos_unity_jornada_seed3.json`

Los registros de eventos se consultan directamente desde
los archivos utilizados por Unity, evitando duplicar
información y manteniendo la correspondencia entre las
simulaciones y sus análisis estadísticos.

#### Archivos de salida

| Archivo | Contenido |
|---|---|
| `graficas/13_series_tiempo_demo.png` | Pronósticos del modo demo, semilla 3. |
| `graficas/13_series_tiempo_jornada.png` | Pronósticos del modo jornada, semilla 3. |
| `graficas/errores_pronosticos_demo.csv` | Resultados del MAE en modo demo. |
| `graficas/errores_pronosticos_jornada.csv` | Resultados del MAE en modo jornada. |

#### Resultados de los pronósticos

Se analizaron las simulaciones correspondientes a los modos demo y jornada, ambas ejecutadas con la semilla 3. En los dos escenarios, los partidos individuales con mayor cantidad de votos emitidos fueron el Partido del Taco (PTA) y Alianza Jalisco Verde (AJV).

| Método | MAE promedio demo | MAE promedio jornada |
|---|---:|---:|
| Tendencia | 0.6500 | 1.9634 |
| Promedio móvil | 1.2500 | 6.9960 |
| Suavización exponencial | 2.0833 | 11.3230 |
| Promedio simple | 8.7304 | 44.7136 |

**Modo demo**

![Series de tiempo en modo demo](graficas/13_series_tiempo_demo.png)

**Modo jornada**

![Series de tiempo en modo jornada](graficas/13_series_tiempo_jornada.png)

El método de tendencia obtuvo el menor error absoluto medio en ambos escenarios y para ambos partidos. Esto se relaciona con su capacidad para adaptarse al crecimiento de los votos acumulados mediante las diferencias observadas entre periodos consecutivos.

Por el contrario, el promedio simple presentó los errores más elevados, debido a que considera observaciones anteriores que incluyen cantidades acumuladas considerablemente menores.

En el modo demo, los votos se concentran durante las primeras horas de la jornada, mientras que en el modo jornada se observa una distribución temporal más amplia.

Estos resultados permiten comparar el desempeño de los métodos dentro de la simulación, pero no representan una predicción de elecciones reales ni garantizan que el método de tendencia sea superior en todos los escenarios posibles.

Como limitación, el análisis utiliza la última salida registrada del agente como aproximación al momento de emisión del voto.

## Experimentos y análisis de resultados

Se desarrolló el archivo `experimentos.py` para evaluar el comportamiento de la simulación electoral bajo diferentes configuraciones.

El objetivo es analizar cómo influyen la cantidad de votantes, el intervalo entre llegadas, el número de mamparas y los eventos externos en la atención de los ciudadanos.

### Ejecución de los experimentos

Desde la carpeta principal del proyecto, ejecutar:

```bash
python experimentos.py
```

El programa utiliza el modelo definido en `modelo_electoral.py` y realiza un total de 90 simulaciones.

La configuración base está compuesta por 80 votantes, un intervalo promedio entre llegadas de 2.5 minutos y tres mamparas.

Se modifica una variable a la vez, manteniendo las demás en sus valores base.

| Variable | Configuraciones evaluadas |
|---|---|
| Número de votantes | 40, 80 y 120 |
| Intervalo promedio entre llegadas | 1.0, 2.5 y 3.0 minutos |
| Número de mamparas | 2, 3 y 4 |

Cada configuración se ejecuta bajo dos condiciones:

- **Sin eventos externos:** se desactivan los eventos de lluvia, ataques de Minions y tornados.
- **Con eventos externos:** se habilitan estos eventos durante la simulación.

En ambas condiciones pueden ocurrir incidentes internos del modelo.

Cada escenario y condición se repite utilizando cinco semillas: `3`, `7`, `11`, `15` y `19`.

En total se realizan nueve escenarios experimentales, dos condiciones y cinco repeticiones por condición. La configuración base se incluye en los tres experimentos.

### Métricas evaluadas

| Métrica | Descripción |
|---|---|
| Votantes atendidos | Cantidad de ciudadanos que completaron su votación. |
| Porcentaje de atención | Porcentaje de ciudadanos que votaron respecto al total de agentes simulados. |
| Fila máxima | Mayor cantidad de personas registrada en la fila de verificación. |
| Tiempo promedio de espera | Tiempo promedio de espera registrado por los ciudadanos que lograron votar. |

### Archivos generados

Los resultados se almacenan en la carpeta `experimentos_resultados/`.

| Archivo | Contenido |
|---|---|
| `repeticiones.csv` | Resultados individuales de las 90 simulaciones. |
| `resumen.csv` | 18 registros correspondientes a los promedios por escenario y condición. |
| Gráficas PNG | Nueve gráficas comparativas de los indicadores experimentales. |

### Resultados principales

#### 1. Influencia de los eventos externos

En la configuración base se obtuvieron los siguientes resultados:

| Indicador | Sin eventos externos | Con eventos externos |
|---|---:|---:|
| Votantes atendidos | 76.6 | 48.4 |
| Porcentaje de atención | 95.75 % | 60.50 % |
| Fila máxima promedio | 15.0 | 16.2 |
| Espera promedio | 4.60 min | 11.91 min |

Los eventos externos redujeron el porcentaje promedio de atención en 35.25 puntos porcentuales. Asimismo, el tiempo promedio de espera aumentó aproximadamente un 159 %.

Estos resultados muestran que las interrupciones de la jornada pueden afectar considerablemente la capacidad de atención de la casilla.

#### 2. Influencia del número de votantes

| Votantes simulados | Atención sin eventos | Atención con eventos |
|---|---:|---:|
| 40 | 94.00 % | 67.50 % |
| 80 | 95.75 % | 60.50 % |
| 120 | 97.67 % | 50.17 % |

Aunque el número absoluto de ciudadanos atendidos aumenta al incrementar la población simulada, la proporción atendida disminuye cuando se habilitan los eventos externos.

Esto evidencia que, bajo las condiciones evaluadas, una mayor población simulada puede incrementar la vulnerabilidad del proceso ante interrupciones.

#### 3. Influencia del intervalo entre llegadas

| Intervalo | Espera sin eventos | Espera con eventos |
|---|---:|---:|
| 1.0 minuto | 33.02 min | 31.15 min |
| 2.5 minutos | 4.60 min | 11.91 min |
| 3.0 minutos | 3.40 min | 11.22 min |

En las simulaciones sin eventos externos, aumentar el intervalo promedio de llegada de 1.0 a 3.0 minutos redujo la espera de 33.02 a 3.40 minutos y la fila máxima promedio de 37.8 a 11.8 personas.

Una llegada más espaciada permite distribuir la demanda de atención y disminuir la congestión.

En el escenario de 1.0 minuto, la espera promedio con eventos externos fue ligeramente menor que sin eventos. Sin embargo, también se atendieron menos ciudadanos. Esto no representa necesariamente una mejora, ya que la espera se calcula considerando únicamente a quienes lograron votar.

#### 4. Influencia del número de mamparas

| Mamparas | Atendidos sin eventos | Atendidos con eventos |
|---|---:|---:|
| 2 | 77.2 | 39.2 |
| 3 | 76.6 | 48.4 |
| 4 | 77.6 | 44.6 |

Sin eventos externos, aumentar el número de mamparas de dos a cuatro redujo la espera promedio de 5.63 a 4.22 minutos.

Con eventos externos, la configuración de tres mamparas obtuvo el mayor promedio de ciudadanos atendidos entre las configuraciones evaluadas.

El incremento de mamparas no garantiza una mejora constante, debido a que el funcionamiento de la casilla también depende de los verificadores, las decisiones de los agentes y los eventos extraordinarios.

### Referencia electoral real

La simulación toma como referencia la casilla C04 de la sección electoral 2524, ubicada en San Pedro Tlaquepaque, Jalisco, correspondiente a las elecciones de 2024.

| Indicador | Dato de referencia |
|---|---:|
| Lista nominal | 694 ciudadanos |
| Votos registrados | 397 |
| Participación electoral | 57.20 % |

La información se obtuvo del Sistema de Consulta de la Estadística de las Elecciones del INE.

Fuente: https://sicee.ine.mx/

Los datos reales se utilizan como referencia contextual. Los partidos ficticios, las decisiones individuales y los eventos extraordinarios corresponden al modelo desarrollado.

### Conclusiones

Los experimentos muestran que el desempeño de la casilla electoral depende de la interacción entre la demanda de atención, los recursos disponibles, las decisiones de los agentes y las interrupciones de la jornada.

El intervalo entre llegadas presentó una influencia importante sobre la congestión y el tiempo de espera. Asimismo, los eventos externos redujeron el porcentaje de ciudadanos atendidos en todos los escenarios evaluados.

El incremento de recursos, como las mamparas, puede mejorar la atención, pero no elimina las limitaciones ocasionadas por otros procesos o eventos extraordinarios.

Los resultados corresponden a cinco repeticiones por escenario y condición. Por lo tanto, deben interpretarse como resultados experimentales del modelo y no como predicciones de una jornada electoral real.