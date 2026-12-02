
# Estados, percepciones, decisiones y acciones de los agentes

## 1. Introducción

El sistema multiagente electoral representa el comportamiento
de los participantes de una jornada electoral mediante agentes
con características individuales, mecanismos de percepción
y reglas de decisión.

Cada agente cumple una función específica dentro del sistema.
Sus acciones pueden modificar el estado del entorno, afectar
a otros agentes e influir en los resultados de la simulación.

Para describir su comportamiento se consideran cuatro elementos:

- Estado: situación actual del agente.
- Percepción: información disponible sobre el entorno.
- Decisión: selección de un comportamiento según las
  condiciones y características del agente.
- Acción: ejecución del comportamiento seleccionado.

## 2. Agente Votante

El votante representa a un ciudadano que intenta participar
en la jornada electoral.

Sus decisiones dependen de características individuales como
la edad, paciencia, estrés, prioridad y comportamiento,
así como de las condiciones del entorno.

| Estado o situación | Percepción | Decisión | Acción |
|---|---|---|---|
| En camino | Condiciones de la casilla | Intentar participar | Llegar a la casilla |
| Llegada | Presencia de lluvia | Formarse, posponer o desistir | Entrar a la fila, regresar posteriormente o retirarse |
| Llegada | Longitud de la fila | Formarse o abandonar | Incorporarse a la fila o retirarse |
| Esperando verificación | Condición de prioridad | Solicitar prioridad o esperar | Adelantar su posición o conservar su lugar |
| Esperando verificación | Estrés y paciencia | Permanecer o abandonar | Continuar esperando o salir de la fila |
| Verificando | Resultado de revisión de credencial | Continuar según la autorización | Dirigirse a la mampara o retirarse |
| Caminando a mampara | Recursos asignados | Continuar el proceso | Desplazarse hacia la zona de votación |
| Esperando mampara | Disponibilidad de mamparas | Esperar asignación | Permanecer en la fila |
| Votación en mampara | Preferencias electorales simuladas | Seleccionar partido y tipo de marca | Marcar las seis boletas |
| Caminando a urna | Boletas completadas | Continuar el proceso | Desplazarse hacia las urnas |
| Depósito de boletas | Proceso de votación completado | Finalizar participación | Depositar boletas y salir |
| Finalizado | Característica de votante tramposo | Intentar votar nuevamente o finalizar | Programar un regreso o terminar su participación |
| Evento extraordinario | Condiciones de riesgo | Continuar o retirarse según las reglas del modelo | Esperar, evacuar, regresar o abandonar |

### 2.1 Reglas de decisión

Las principales reglas del agente votante son:

- Cuando llueve y el votante no ha pospuesto previamente
  su llegada, existe una probabilidad del 35% de posponer
  y del 10% de desistir.
- Si la fila supera las 40 personas y el votante no es
  prioritario, existe una probabilidad del 30% de abandonar.
- Un votante prioritario puede solicitar pasar primero
  con una probabilidad del 90% cuando existe una fila.
- El estrés aumenta durante la espera y puede incrementarse
  adicionalmente por la exposición a la lluvia.
- Si el estrés alcanza o supera el umbral individual de
  tolerancia, el votante abandona la fila.
- Los votantes identificados como tramposos pueden intentar
  emitir un segundo voto.

Estas reglas permiten generar comportamientos diferentes
entre agentes expuestos a condiciones similares.

## 3. Agente Funcionario

El funcionario representa al personal encargado de verificar
la identidad de los ciudadanos y permitir su acceso al
proceso de votación.

| Estado o situación | Percepción | Decisión | Acción |
|---|---|---|---|
| Instalación | Disponibilidad del personal | Participar según su asignación | Ocupar su puesto |
| Disponible | Existencia de votantes en fila | Atender al ciudadano asignado | Iniciar verificación |
| Verificación | Credencial y registro del ciudadano | Autorizar o rechazar | Emitir resultado de revisión |
| Credencial válida | Ciudadano habilitado | Autorizar participación | Permitir acceso a mampara |
| Credencial vencida | Documento no vigente | Rechazar participación | Impedir el acceso |
| Ciudadano no registrado | Ausencia en lista nominal | Rechazar participación | Finalizar su atención |
| Casilla equivocada | Registro correspondiente a otra casilla | Redirigir al ciudadano | Enviarlo a la casilla contigua |
| Intento de doble voto | Registro de voto previo | Detectar irregularidad | Rechazar el segundo intento cuando se detecta |
| Atención terminada | Recurso liberado | Continuar atendiendo | Procesar al siguiente votante |

### 3.1 Reglas de decisión

El funcionario utiliza el método revisar_credencial()
para determinar el resultado de la verificación.

Cuando un ciudadano intenta votar nuevamente, el modelo
establece una probabilidad del 99% de detectar el intento
y una probabilidad del 1% de no detectarlo.

La disponibilidad del funcionario y la asignación de
votantes son administradas por el modelo central.

## 4. Agente Presidente

El presidente es una especialización del agente Funcionario.

Además de las funciones heredadas, posee mecanismos de
decisión relacionados con la organización de la casilla,
la resolución de conflictos y los eventos extraordinarios.

| Estado o situación | Percepción | Decisión | Acción |
|---|---|---|---|
| Instalación | Ausencia de funcionarios | Cubrir puestos disponibles mediante las reglas del modelo | Sustituir personal |
| Jornada electoral | Presencia de lluvia | Mover o conservar la fila | Organizar el traslado bajo techo |
| Conflicto | Pelea entre ciudadanos | Retirar o no al ciudadano conflictivo | Intervenir en la situación |
| Ataque de Minions | Cantidad de atacantes | Determinar si se protege la urna | Coordinar la respuesta de la casilla |
| Tornado | Afectación de la casilla | Reubicar o suspender definitivamente | Continuar en otra ubicación o finalizar la operación |
| Escrutinio | Boleta con marca ambigua | Clasificar como válida o nula | Registrar la clasificación |
| Recuento | Protesta de representante | Procesar la solicitud según el modelo | Incorporar tiempo adicional al escrutinio |

### 4.1 Reglas de decisión

En la versión de referencia del modelo se establecen las
siguientes probabilidades:

| Decisión | Probabilidad |
|---|---:|
| Mover la fila bajo techo cuando no existe protección | 70% |
| Retirar a un ciudadano conflictivo | 15% |
| Clasificar una boleta ambigua como nula | 70% |
| Clasificar una boleta ambigua como válida | 30% |
| Reubicar la casilla después de un tornado | 75% |

La protección de las urnas depende de la cantidad de
atacantes presentes en el evento extraordinario.

Estas decisiones afectan la continuidad de la votación,
los tiempos de atención y la conservación de las boletas.

## 5. Agente Representante

El representante supervisa los intereses de un partido
político durante la jornada electoral.

Cada representante posee un atributo de combatividad,
generado mediante una distribución uniforme entre
0.1 y 0.5.

| Estado o situación | Percepción | Decisión | Acción |
|---|---|---|---|
| Supervisión | Desarrollo de la jornada | Observar el proceso | Permanecer como representante |
| Escrutinio | Clasificación de boletas | Aceptar el resultado o protestar cuando corresponde | Continuar la supervisión o solicitar revisión |
| Voto ambiguo clasificado como nulo | Resultado desfavorable | Protestar según su combatividad | Generar una solicitud de recuento |
| Recuento | Revisión adicional | Continuar la supervisión | Participar en el seguimiento del conteo |

### 5.1 Reglas de decisión

El método decidir_protestar() utiliza el atributo
combatividad como probabilidad de presentar una protesta.

Cuando se genera un recuento, el modelo incorpora un
tiempo adicional de entre 5 y 15 minutos al escrutinio.

Esto permite representar el efecto de las controversias
electorales sobre la duración total de la jornada.

## 6. Agente CAE

El Capacitador Asistente Electoral participa en la etapa
final de la simulación, relacionada con el traslado y
la transmisión de los resultados electorales al PREP.

| Estado o situación | Percepción | Decisión o regla | Acción |
|---|---|---|---|
| Espera | Escrutinio en desarrollo | Esperar resultados | Permanecer disponible |
| Recepción de resultados | Finalización del conteo | Iniciar proceso de transmisión | Programar traslado |
| Traslado | Tiempo de viaje generado | Continuar el procedimiento | Transportar la documentación |
| Transmisión | Documentación disponible | Completar el registro | Transmitir resultados al PREP |

### 6.1 Comportamiento

El método transmitir() calcula el tiempo necesario
para el traslado y la captura de los resultados.

El tiempo de traslado se genera mediante una distribución
lognormal con mediana de 20 minutos y parámetro sigma de 0.4.

También se incorpora un tiempo adicional de entre
2 y 5 minutos para la captura de la información.

A diferencia del votante y del presidente, el CAE
presenta un comportamiento principalmente procedimental,
con variabilidad en los tiempos de ejecución.

## 7. Entorno: Casilla electoral

La casilla representa el entorno compartido en el que
interactúan los agentes.

No constituye un agente autónomo, pero almacena las
condiciones que determinan las acciones disponibles.

| Estado del entorno | Condición | Efecto sobre los agentes |
|---|---|---|
| En instalación | Preparación de recursos y personal | Los ciudadanos pueden esperar la apertura |
| Abierta | Recursos operativos | Se permite la atención de votantes |
| Bajo lluvia | Evento climático activo | Aumenta el estrés y pueden ocurrir abandonos |
| Pausada | Incidente temporal | Se interrumpe temporalmente la atención |
| Suspendida | Evento extraordinario | Se retrasa o interrumpe el proceso electoral |
| Reubicada | Decisión de continuar en otra ubicación | Se permite reanudar la votación |
| Cerrada | Fin del horario de recepción | No se aceptan nuevas llegadas |
| En escrutinio | Atención de votantes finalizada | Se realiza el conteo de boletas |
| Resultados transmitidos | Proceso PREP completado | Finaliza la jornada normal |
| Suspensión definitiva | Imposibilidad de continuar | Se interrumpe la operación electoral |

## 8. Coordinación mediante ModeloElectoral

La clase ModeloElectoral administra la ejecución de
los agentes mediante una simulación de eventos discretos.

Sus responsabilidades incluyen:

- Crear y registrar agentes.
- Programar las llegadas de los votantes.
- Administrar filas y recursos.
- Ejecutar los eventos en orden temporal.
- Coordinar las decisiones de los agentes.
- Gestionar eventos climáticos y extraordinarios.
- Registrar incidentes y resultados electorales.
- Generar información para el análisis estadístico.
- Exportar eventos para su representación en Unity.

El modelo central no representa un ciudadano ni un
funcionario, sino el mecanismo de coordinación de
la simulación.

## 9. Autonomía y comportamiento emergente

La autonomía de los agentes se manifiesta mediante
sus atributos individuales, reglas de percepción y
métodos de decisión.

Por ejemplo, dos votantes expuestos a la misma fila
pueden reaccionar de manera diferente debido a sus
niveles de paciencia, estrés y prioridad.

Las decisiones individuales generan efectos colectivos,
como:

- Formación y crecimiento de filas.
- Variación de los tiempos de espera.
- Abandono de ciudadanos.
- Diferencias en la participación electoral.
- Retrasos ocasionados por incidentes.
- Recuentos durante el escrutinio.
- Variación en los tiempos de transmisión al PREP.

Estos comportamientos permiten analizar cómo las
interacciones individuales y las condiciones del
entorno afectan el funcionamiento global del sistema.

## 10. Alcance y actualización

Las tablas presentan tanto estados registrados directamente
en el código como situaciones funcionales utilizadas para
describir el comportamiento de los agentes.

No todos los agentes poseen una máquina de estados
explícita. Algunas acciones son coordinadas directamente
por ModeloElectoral.

Las probabilidades y reglas corresponden a la versión
de referencia del modelo electoral.

La documentación deberá verificarse nuevamente después
de integrar la versión definitiva, especialmente en lo
relacionado con la firma del acta, los protocolos de
comunicación y la suspensión definitiva de la jornada.


## 11. Ejemplo del ciclo percepción-decisión-acción

El siguiente diagrama representa el comportamiento
del agente votante durante la espera en la fila de
verificación.

```mermaid
flowchart TD
    A[Percibir entorno] --> B[Consultar longitud de fila y clima]
    B --> C[Actualizar estrés]
    C --> D{Estrés alcanza el umbral de tolerancia}
    D -->|Sí| E[Abandonar fila]
    D -->|No| F[Permanecer en fila]
    F --> G{Modelo asigna verificador}
    G -->|No| A
    G -->|Sí| H[Iniciar verificación]
    E --> I[Finalizar participación]
```

El ciclo permite representar la autonomía del votante
mediante la percepción de las condiciones del entorno,
la evaluación de su estado interno y la ejecución de
una acción.
