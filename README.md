# Simulación multiagente del proceso electoral

## Estructura del proyecto

| Archivo | Descripción |
|---|---|
| modelo_electoral.py | Modelo principal de la simulación y comportamiento de los agentes. |
| requirements.txt | Dependencias necesarias para ejecutar el proyecto. |
| README.md | Documentación del proyecto. |
| .gitignore | Archivos y carpetas que no se deben subir al repositorio. |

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
- No subir archivos temporales o generados automáticamente.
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