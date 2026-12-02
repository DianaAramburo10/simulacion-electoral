
# Análisis de la comunicación y autonomía de los agentes

## 1. Introducción

La comunicación entre agentes constituye un elemento
fundamental del sistema multiagente electoral, ya que
permite coordinar las actividades individuales y responder
a las condiciones cambiantes del entorno.

El sistema utiliza protocolos de comunicación inspirados
en FIPA (Foundation for Intelligent Physical Agents),
mediante mensajes que representan solicitudes,
notificaciones, aceptaciones y rechazos.

Los diagramas de secuencia correspondientes a cada
protocolo se encuentran en:

[Protocolos de comunicación entre agentes](protocolos_comunicacion.md)

## 2. Mecanismo de comunicación

De acuerdo con el diseño documentado, los mensajes se
envían mediante la siguiente función:

    modelo.enviar(t, emisor, receptor, performativa, contenido)

Los componentes del mensaje son:

| Componente | Descripción |
|---|---|
| t | Tiempo de simulación en el que ocurre la comunicación |
| emisor | Agente que origina el mensaje |
| receptor | Agente destinatario del mensaje |
| performativa | Intención comunicativa |
| contenido | Información o solicitud transmitida |

El receptor procesa el mensaje mediante su método
recibir(), de acuerdo con las reglas de comportamiento
establecidas para su tipo de agente.

El mecanismo documentado contempla el almacenamiento
de los mensajes en mensajes_agentes.csv, lo que permite
analizar las interacciones durante la jornada electoral.

## 3. Performativas utilizadas

| Performativa | Propósito | Ejemplo |
|---|---|---|
| request | Solicitar una acción | Solicitar una credencial |
| inform | Comunicar información | Informar que el acta está lista |
| agree | Aceptar una solicitud o confirmar una acción | Autorizar el acceso a la mampara |
| refuse | Rechazar una solicitud o acción | Impedir la votación por credencial inválida |

El uso de performativas permite distinguir la intención
de cada mensaje y representar explícitamente las
interacciones entre los agentes.

El sistema se inspira en FIPA, sin afirmar que implementa
la totalidad del estándar FIPA ACL.

## 4. Análisis de los protocolos

### 4.1 Verificación de credencial

Agentes participantes:

- Funcionario.
- Votante.

El funcionario solicita la credencial mediante un mensaje
request. El votante responde con un mensaje inform que
comunica la condición de su credencial.

El funcionario evalúa la información y responde mediante
agree o refuse, dependiendo del resultado de la revisión.

Autonomía:

El funcionario aplica sus reglas de verificación para
determinar si el ciudadano puede continuar con el proceso.

Impacto en la simulación:

- Control del acceso a las mamparas.
- Identificación de irregularidades.
- Prevención de intentos de doble voto.
- Variación de los tiempos de atención.
- Modificación de la cantidad de ciudadanos que votan.

### 4.2 Prioridad en la fila

Agentes participantes:

- Votante.
- Presidente.

Un votante con condición de prioridad puede solicitar
atención preferencial mediante un mensaje request.

El presidente responde con un mensaje agree, permitiendo
que el ciudadano adelante su posición en la fila.

Autonomía:

La solicitud depende de las características individuales
del votante y de las condiciones de la fila.

Impacto en la simulación:

- Reorganización de la fila de verificación.
- Atención preferencial a ciudadanos prioritarios.
- Variación de los tiempos de espera individuales.
- Representación de condiciones de accesibilidad.

### 4.3 Traslado de la fila bajo techo

Agentes participantes:

- Presidente.
- Votantes en la fila.

Cuando comienza a llover, el presidente puede decidir
trasladar la fila hacia una zona protegida.

El presidente envía un mensaje request a los votantes,
quienes responden mediante agree.

Como consecuencia del traslado, el estrés de los
votantes disminuye 10 puntos, sin bajar de cero.

Autonomía:

El presidente responde a las condiciones climáticas
mediante sus reglas de decisión.

Los votantes ejecutan la acción establecida por el
protocolo de comunicación.

Impacto en la simulación:

- Disminución del estrés de los ciudadanos.
- Posible reducción de abandonos posteriores.
- Interrupción temporal de la atención.
- Modificación de los tiempos de espera.

### 4.4 Retiro de un votante conflictivo

Agentes participantes:

- Presidente.
- Votante involucrado en una pelea.

Cuando ocurre un conflicto, el presidente puede decidir
intervenir y solicitar que un ciudadano se retire.

La solicitud se representa mediante request y el votante
responde mediante agree.

Autonomía:

El presidente evalúa la situación mediante sus reglas
de intervención ante conflictos.

Impacto en la simulación:

- Retiro de ciudadanos conflictivos.
- Modificación de la cantidad de personas en fila.
- Interrupción temporal de la atención.
- Posible reducción de conflictos posteriores.

### 4.5 Protesta durante el escrutinio

Agentes participantes:

- Representante de partido.
- Presidente.

Cuando una boleta dudosa es clasificada como nula,
el representante puede solicitar un recuento mediante
un mensaje request.

El presidente responde mediante agree y se incorpora
un tiempo adicional de entre 5 y 15 minutos al
escrutinio.

Autonomía:

La decisión de protestar depende del nivel individual
de combatividad del representante.

Por lo tanto, diferentes representantes pueden reaccionar
de manera distinta ante situaciones similares.

Impacto en la simulación:

- Incremento de la cantidad de recuentos.
- Aumento de la duración del escrutinio.
- Retraso potencial en la transmisión al PREP.
- Representación de controversias electorales.

### 4.6 Entrega del acta al CAE

Agentes participantes:

- Presidente.
- Capacitador Asistente Electoral (CAE).

Una vez que el acta se encuentra lista, el presidente
envía un mensaje inform al CAE.

El CAE responde mediante agree y procede con el
traslado y transmisión de los resultados al Programa
de Resultados Electorales Preliminares (PREP).

Autonomía:

El CAE responde a la recepción de información mediante
un comportamiento principalmente procedimental.

Impacto en la simulación:

- Coordinación de la etapa final de la jornada.
- Dependencia temporal entre escrutinio y PREP.
- Registro de los resultados electorales.
- Variabilidad en el tiempo total de operación.

## 5. Resumen de las interacciones

| Protocolo | Emisor inicial | Receptor inicial | Tipo de interacción | Efecto principal |
|---|---|---|---|---|
| Verificación | Funcionario | Votante | Validación | Control de acceso |
| Prioridad | Votante | Presidente | Solicitud de atención | Reorganización de fila |
| Traslado bajo techo | Presidente | Votante | Coordinación | Reducción del estrés |
| Retiro de revoltoso | Presidente | Votante | Resolución de conflicto | Retiro de ciudadano |
| Protesta | Representante | Presidente | Supervisión y revisión | Aumento del tiempo de escrutinio |
| Entrega del acta | Presidente | CAE | Transferencia de información | Transmisión al PREP |

## 6. Comunicación y autonomía

La autonomía se manifiesta mediante la capacidad de
los agentes para seleccionar acciones de acuerdo con
sus características individuales y las condiciones
del entorno.

No todos los agentes presentan el mismo grado de
autonomía.

El votante posee reglas relacionadas con su paciencia,
estrés, prioridad y participación electoral.

El presidente toma decisiones ante situaciones que
afectan la operación de la casilla.

El representante decide si protesta dependiendo de
su nivel de combatividad.

El funcionario aplica reglas de validación y el CAE
ejecuta principalmente procedimientos asociados con
la etapa final de la jornada.

La comunicación permite que estas acciones individuales
se coordinen y produzcan efectos sobre otros agentes
y sobre el estado general del sistema.

Aunque existen respuestas predeterminadas en algunos
protocolos, las condiciones que originan las interacciones
pueden variar entre ejecuciones.

## 7. Cooperación y conflictos

El sistema representa interacciones cooperativas y
situaciones de conflicto.

Las interacciones cooperativas incluyen:

- Verificación de credenciales.
- Atención prioritaria.
- Protección de los votantes ante la lluvia.
- Entrega de resultados al CAE.

Las situaciones de conflicto incluyen:

- Intentos de doble voto.
- Rechazo de credenciales.
- Peleas entre ciudadanos.
- Protestas durante el escrutinio.

Estas interacciones permiten representar una jornada
electoral con comportamientos variables y situaciones
que requieren coordinación entre los participantes.

## 8. Comportamiento emergente

Las decisiones individuales y la comunicación entre
agentes pueden producir efectos colectivos.

Por ejemplo, una lluvia puede aumentar el estrés
de los votantes, provocar abandonos y modificar
la cantidad de ciudadanos atendidos.

La decisión del presidente de trasladar la fila
bajo techo puede disminuir el estrés y modificar
el comportamiento posterior de los ciudadanos.

De manera similar, las protestas individuales de
los representantes pueden incrementar la duración
total del escrutinio y retrasar la transmisión
de los resultados.

Estos efectos permiten estudiar cómo las interacciones
locales influyen en el funcionamiento global del sistema.

## 9. Registro y validación de mensajes

El diseño contempla el archivo mensajes_agentes.csv
como evidencia de la comunicación entre agentes.

Su análisis permitirá:

- Identificar los agentes participantes.
- Consultar el orden temporal de los mensajes.
- Verificar las performativas utilizadas.
- Relacionar las comunicaciones con eventos electorales.
- Comprobar la ejecución de los protocolos.
- Incorporar ejemplos al documento final.

La validación se realizará utilizando los registros
generados por la versión definitiva del modelo.

## 10. Conclusión

Los protocolos de comunicación permiten representar
las relaciones funcionales entre los participantes
de la jornada electoral.

La combinación de atributos individuales, percepción
del entorno, reglas de decisión e intercambio de
mensajes permite modelar la coordinación, cooperación
y resolución de conflictos dentro de la casilla.

Las interacciones contribuyen a generar resultados
variables relacionados con la participación electoral,
los tiempos de espera, los incidentes y la duración
de las diferentes etapas de la jornada.


## 11. Diagrama general de comunicación

El siguiente diagrama resume los seis protocolos
de comunicación documentados para el sistema electoral.

```mermaid
flowchart TD
    F[Funcionario]
    V[Votante]
    P[Presidente]
    R[Representante]
    C[CAE]

    F <-->|1. Verificación de credencial| V
    V -->|2. Solicitud de prioridad| P
    P -->|3. Traslado bajo techo| V
    P -->|4. Retiro por conflicto| V
    R -->|5. Solicitud de recuento| P
    P -->|6. Entrega del acta| C
```

Las flechas representan la dirección inicial de
las interacciones. Los intercambios completos se
detallan en los diagramas de secuencia de cada
protocolo.
