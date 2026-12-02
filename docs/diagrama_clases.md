
# Diagrama de clases del sistema multiagente electoral

## 1. Descripción general

El sistema electoral se implementa mediante la biblioteca Mesa
de Python, utilizando una arquitectura basada en agentes y una
simulación de eventos discretos.

Cada agente posee atributos y comportamientos particulares que
le permiten participar en las diferentes etapas de la jornada
electoral.

El modelo central coordina los recursos disponibles, procesa los
eventos programados y registra las interacciones y resultados
generados durante la simulación.

## 2. Diagrama de clases UML

```mermaid
classDiagram
    direction TB

    class MesaAgent {
        <<framework>>
    }

    class MesaModel {
        <<framework>>
    }

    class Votante {
        +int id
        +int edad
        +str genero
        +str estado
        +float paciencia
        +float estres
        +float espera
        +bool prioritario
        +bool ya_voto
        +percibir()
        +decidir_formarse()
        +decidir_prioridad()
        +actualizar_estres()
        +decidir_en_fila()
        +marcar_boletas()
        +decidir_votar_otra_vez()
        +actuar(evento, t, recurso)
    }

    class Funcionario {
        +str rol
        +bool presente
        +str origen
        +revisar_credencial(votante)
        +actuar(votante, recurso, t)
    }

    class Presidente {
        +decidir_mover_fila()
        +decidir_sacar_revoltoso()
        +decidir_voto_dudoso()
        +decidir_reubicar()
        +proteger_urna(atacantes)
    }

    class Representante {
        +str partido
        +float combatividad
        +decidir_protestar()
    }

    class CAE {
        +transmitir(t)
    }

    class Casilla {
        +bool instalada
        +bool suspendida
        +bool cerrada
        +bool lloviendo
        +bool robada
        +bool techo
        +dict urna
        +dict resultados
        +int votos_perdidos
        +int recuentos
        +str estado_prep
        +puede_atender(t)
    }

    class ModeloElectoral {
        +str MODO
        +int SEMILLA
        +int N_DEMO
        +int LISTA_NOMINAL
        +float INTERVALO_LLEGADAS
        +int NUM_MAMPARAS
        +bool EVENTOS_EXTERNOS
        +float t_min
        +list eventos
        +list eventos_unity
        +deque fila_verificacion
        +deque fila_mampara
        +crear_votante(numero)
        +llegada_votante(votante, t)
        +formar(votante, t)
        +verificar(t)
        +mampara(t)
        +depositar(votante, t)
        +fin_escrutinio(t)
        +prep(t)
    }

    MesaAgent <|-- Votante
    MesaAgent <|-- Funcionario
    MesaAgent <|-- Representante
    MesaAgent <|-- CAE
    Funcionario <|-- Presidente
    MesaModel <|-- ModeloElectoral

    ModeloElectoral "1" *-- "1" Casilla : contiene
    ModeloElectoral "1" o-- "0..*" Votante : coordina
    ModeloElectoral "1" o-- "1..*" Funcionario : administra
    ModeloElectoral "1" o-- "1" Presidente : dirige casilla
    ModeloElectoral "1" o-- "4" Representante : registra
    ModeloElectoral "1" o-- "1" CAE : coordina

    Funcionario ..> Votante : verifica
    Presidente ..> Casilla : toma decisiones
    Representante ..> Presidente : protesta
    Votante ..> Casilla : percibe entorno
    Presidente ..> CAE : comunica resultados
```

## 3. Descripción de las clases

### 3.1 Votante

Representa a un ciudadano que participa en la jornada electoral.

Sus atributos incluyen edad, género, paciencia, estrés,
prioridad, tiempo de espera y estado de participación.

El agente percibe las condiciones del entorno y toma decisiones
relacionadas con su llegada, permanencia en la fila, solicitud
de prioridad, abandono y emisión del voto.

### 3.2 Funcionario

Representa al personal encargado de atender a los ciudadanos
dentro de la casilla electoral.

Verifica las credenciales, identifica irregularidades y
participa en el procesamiento de los votantes.

Sus atributos permiten representar la disponibilidad del
funcionario, su rol y el origen de su nombramiento.

### 3.3 Presidente

Es una especialización de la clase Funcionario.

Además de las responsabilidades heredadas, posee mecanismos
de decisión ante situaciones que afectan el funcionamiento
de la casilla.

Puede decidir mover la fila bajo techo, retirar ciudadanos
conflictivos, clasificar votos dudosos, proteger las urnas
y determinar la reubicación de la casilla.

### 3.4 Representante

Representa a los partidos políticos que supervisan el
desarrollo de la jornada electoral.

Cada representante posee un nivel de combatividad que
influye en su probabilidad de presentar protestas durante
el escrutinio.

Sus decisiones pueden generar recuentos y aumentar la
duración del proceso electoral.

### 3.5 CAE

Representa al Capacitador Asistente Electoral.

Dentro del modelo, su función consiste en gestionar el
tiempo asociado al traslado y transmisión de los resultados
electorales al Programa de Resultados Electorales
Preliminares (PREP).

### 3.6 Casilla

Representa el entorno en el que interactúan los agentes.

Almacena el estado operativo de la casilla, las condiciones
climáticas, las urnas, los resultados electorales, los
incidentes y los indicadores asociados al escrutinio.

Esta clase no hereda de mesa.Agent, debido a que representa
el entorno de simulación y no un agente autónomo.

### 3.7 ModeloElectoral

Es la clase principal encargada de coordinar la simulación.

Administra la creación de agentes, las filas de espera,
la disponibilidad de recursos, la programación de eventos,
el avance temporal y el registro de resultados.

También permite configurar diferentes escenarios mediante
parámetros como la cantidad de votantes, el intervalo de
llegadas, el número de mamparas y la activación de eventos
extraordinarios.

## 4. Relaciones entre clases

### Herencia

Las clases Votante, Funcionario, Representante y CAE
heredan de mesa.Agent.

Presidente hereda de Funcionario, reutilizando sus atributos
y comportamientos y agregando capacidades de decisión.

ModeloElectoral hereda de mesa.Model.

### Composición

ModeloElectoral contiene una instancia de Casilla, creada
durante la inicialización de la simulación.

### Agregación

ModeloElectoral administra los agentes participantes,
incluyendo votantes, funcionarios, representantes,
presidente y CAE.

El presidente también forma parte del personal de mesa,
por lo que no representa un funcionario adicional
independiente de dicha colección.

### Dependencia e interacción

Los agentes interactúan entre sí y con el entorno durante
las distintas etapas electorales.

El funcionario verifica al votante, el presidente toma
decisiones sobre las condiciones de la casilla, los
representantes pueden solicitar recuentos y el CAE
participa en la transmisión de resultados.

Estas interacciones pueden estar coordinadas por el
modelo central y por los protocolos de comunicación
entre agentes.

## 5. Autonomía de los agentes

Los agentes cuentan con atributos individuales y métodos
de decisión que permiten generar comportamientos variables.

Por ejemplo, un votante puede decidir abandonar la fila
cuando su nivel de estrés supera su umbral de tolerancia.

De manera similar, un representante puede decidir protestar
según su nivel de combatividad, mientras que el presidente
puede responder ante incidentes climáticos o situaciones
extraordinarias.

El modelo central coordina la ejecución de estas decisiones,
pero los comportamientos dependen de las características
individuales de los agentes y de las condiciones del entorno.

## 6. Alcance del diagrama

El diagrama presenta los atributos y métodos principales
de las clases, omitiendo funciones auxiliares para facilitar
su lectura.

MesaAgent y MesaModel representan las clases externas
mesa.Agent y mesa.Model, respectivamente.

Las relaciones UML representan una abstracción de la
estructura y las interacciones funcionales del sistema.

Los atributos y métodos deberán revisarse nuevamente
después de integrar la versión definitiva del modelo.
