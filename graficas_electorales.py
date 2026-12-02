
import json
from pathlib import Path

import matplotlib.pyplot as plt
import pandas as pd


# Carpeta donde se encuentra este script
CARPETA = Path(__file__).resolve().parent

ARCHIVO_CSV = CARPETA / "metricas_mesa.csv"
ARCHIVO_JSON = CARPETA / "eventos_unity.json"
CARPETA_SALIDA = CARPETA / "graficas"

CARPETA_SALIDA.mkdir(exist_ok=True)


# 1. CARGAR DATOS

datos = pd.read_csv(ARCHIVO_CSV)

with open(ARCHIVO_JSON, "r", encoding="utf-8") as archivo:
    eventos = json.load(archivo)

# Convertir minutos simulados a horas del día.
# La simulación comienza a las 07:30.
datos["Hora"] = 7.5 + datos["Tiempo_min"] / 60

# Evitar registros repetidos del mismo instante
datos = datos.sort_values("Tiempo_min")


# 2. IDENTIFICAR EVENTOS EXTRAORDINARIOS

tipos_importantes = {
    "Ataque": ("Ataque Minions", "red"),
    "Tornado": ("Tornado", "purple"),
    "Lluvia": ("Lluvia", "steelblue")
}

eventos_importantes = []

for evento in eventos:
    tipo = evento.get("tipo")

    if tipo in tipos_importantes:
        nombre, color = tipos_importantes[tipo]

        eventos_importantes.append({
            "hora": 7.5 + evento["t_min"] / 60,
            "nombre": nombre,
            "color": color
        })


def configurar_grafica(titulo, eje_y):
    plt.title(titulo, fontsize=14, fontweight="bold")
    plt.xlabel("Hora del día")
    plt.ylabel(eje_y)
    plt.grid(alpha=0.25)
    plt.xlim(7.5, 21.5)


def marcar_eventos():
    """Dibuja líneas verticales para eventos externos."""
    etiquetas_usadas = set()

    for evento in eventos_importantes:
        nombre = evento["nombre"]

        etiqueta = (
            nombre if nombre not in etiquetas_usadas else None
        )

        plt.axvline(
            evento["hora"],
            color=evento["color"],
            linestyle="--",
            alpha=0.7,
            linewidth=1.5,
            label=etiqueta
        )

        etiquetas_usadas.add(nombre)


def guardar_grafica(nombre):
    ruta = CARPETA_SALIDA / nombre
    plt.tight_layout()
    plt.savefig(ruta, dpi=200, bbox_inches="tight")
    plt.close()
    print(f"Gráfica guardada: {ruta}")


# 3. GRÁFICA DE FILAS

plt.figure(figsize=(12, 6))

plt.plot(
    datos["Hora"],
    datos["Fila_verificacion"],
    label="Fila de verificación",
    color="royalblue",
    linewidth=2
)

plt.plot(
    datos["Hora"],
    datos["Fila_mampara"],
    label="Fila de mamparas",
    color="darkorange",
    linewidth=2
)

configurar_grafica(
    "Longitud de las filas durante la jornada",
    "Número de personas en espera"
)

marcar_eventos()
plt.legend()
guardar_grafica("01_filas.png")


# 4. GRÁFICA DE VOTANTES ATENDIDOS

plt.figure(figsize=(12, 6))

plt.plot(
    datos["Hora"],
    datos["Votantes_atendidos"],
    color="seagreen",
    linewidth=2,
    label="Votantes atendidos"
)

configurar_grafica(
    "Votantes atendidos durante la jornada",
    "Número acumulado de votantes"
)

marcar_eventos()
plt.legend()
guardar_grafica("02_votantes_atendidos.png")


# 5. GRÁFICA DEL TIEMPO PROMEDIO DE ESPERA

plt.figure(figsize=(12, 6))

plt.plot(
    datos["Hora"],
    datos["Espera_promedio"],
    color="darkmagenta",
    linewidth=2,
    label="Espera promedio acumulada"
)

configurar_grafica(
    "Evolución del tiempo promedio de espera",
    "Tiempo de espera (minutos)"
)

marcar_eventos()
plt.legend()
guardar_grafica("03_tiempo_espera.png")


# 6. COMPARACIÓN DE INDICADORES

total_atendidos = int(datos["Votantes_atendidos"].max())
fila_maxima = int(datos["Fila_maxima"].max())
espera_final = float(datos["Espera_promedio"].iloc[-1])

indicadores = [
    "Votantes atendidos",
    "Fila máxima"
]

valores = [
    total_atendidos,
    fila_maxima
]

plt.figure(figsize=(9, 5))

barras = plt.bar(
    indicadores,
    valores,
    color=["seagreen", "royalblue"]
)

for barra in barras:
    altura = barra.get_height()

    plt.text(
        barra.get_x() + barra.get_width() / 2,
        altura + 0.5,
        str(int(altura)),
        ha="center",
        fontweight="bold"
    )

plt.title(
    "Indicadores de la simulación electoral",
    fontsize=14,
    fontweight="bold"
)

plt.ylabel("Número de personas")
plt.ylim(0, max(valores) * 1.2)
plt.grid(axis="y", alpha=0.2)

guardar_grafica("04_indicadores.png")


# 7. RESUMEN EN TERMINAL

print("\n" + "=" * 45)
print("RESUMEN DE LA SIMULACIÓN")
print("=" * 45)

print(f"Votantes atendidos: {total_atendidos}")
print(f"Fila máxima: {fila_maxima}")
print(f"Espera promedio final: {espera_final:.2f} min")
print(f"Eventos registrados: {len(eventos)}")

print("\nEventos extraordinarios:")

for evento in eventos_importantes:
    print(
        f"- {evento['nombre']} "
        f"(hora decimal: {evento['hora']:.2f})"
    )



# 8. RESULTADOS ELECTORALES

ARCHIVO_RESULTADOS = CARPETA / "resultados_elecciones.csv"

colores_partidos = {
    "Partido del Taco": "#D97706",
    "Movimiento Tapatío": "#2563EB",
    "Alianza Jalisco Verde": "#16A34A",
    "Frente Nopal": "#9333EA",
    "Coalición doble marca PTA+FN": "#DB2777",
    "Votos nulos": "#9CA3AF",
    "No registrados": "#64748B"
}

if ARCHIVO_RESULTADOS.exists():

    resultados = pd.read_csv(ARCHIVO_RESULTADOS)

    elecciones = resultados["Eleccion"].unique()

    fig, ejes = plt.subplots(3, 2, figsize=(16, 15))
    ejes = ejes.flatten()

    ganadores = []

    for i, eleccion in enumerate(elecciones):

        resultado = resultados[
            resultados["Eleccion"] == eleccion
        ]

        votos = resultado.groupby("Partido")["Votos"].sum()

        # Agrupar los votos correspondientes a la coalición
        candidaturas = {
            "Coalición PTA + FN": (
                votos.get("Partido del Taco", 0)
                + votos.get("Frente Nopal", 0)
                + votos.get("Coalición doble marca PTA+FN", 0)
            ),
            "Movimiento Tapatío": votos.get(
                "Movimiento Tapatío", 0
            ),
            "Alianza Jalisco Verde": votos.get(
                "Alianza Jalisco Verde", 0
            )
        }

        maximo = max(candidaturas.values())

        if maximo == 0:
            ganador = "Sin votos válidos"
        else:
            ganador = " / ".join(
                nombre for nombre, cantidad
                in candidaturas.items()
                if cantidad == maximo
            )

        ganadores.append({
            "Eleccion": eleccion,
            "Ganador": ganador,
            "Votos": maximo
        })

        ax = ejes[i]

        barras = ax.barh(
            resultado["Partido"],
            resultado["Votos"],
            color=[
                colores_partidos.get(p, "gray")
                for p in resultado["Partido"]
            ]
        )

        ax.bar_label(barras, padding=3)
        ax.invert_yaxis()

        ax.set_title(
            f"{eleccion}\nGanador por votos: {ganador}",
            fontsize=11,
            fontweight="bold"
        )

        ax.set_xlabel("Número de votos")
        ax.set_xlim(0, max(1, resultado["Votos"].max() * 1.25))
        ax.grid(axis="x", alpha=0.2)

    for j in range(len(elecciones), len(ejes)):
        ejes[j].set_visible(False)

    fig.suptitle(
        "Resultados de las seis elecciones",
        fontsize=18,
        fontweight="bold"
    )

    guardar_grafica("05_resultados_elecciones.png")

    # 9. GANADORES POR ELECCIÓN

    df_ganadores = pd.DataFrame(ganadores)

    plt.figure(figsize=(12, 7))

    barras = plt.barh(
        df_ganadores["Eleccion"],
        df_ganadores["Votos"],
        color="slateblue"
    )

    for barra, (_, fila) in zip(
        barras, df_ganadores.iterrows()
    ):
        plt.text(
            barra.get_width() + 0.5,
            barra.get_y() + barra.get_height() / 2,
            f"{fila['Ganador']} ({fila['Votos']})",
            va="center",
            fontsize=10
        )

    plt.title(
        "Ganadores por elección",
        fontsize=14,
        fontweight="bold"
    )

    plt.xlabel("Votos de la candidatura ganadora")
    plt.xlim(0, max(1, df_ganadores["Votos"].max() * 1.8))
    plt.gca().invert_yaxis()
    plt.grid(axis="x", alpha=0.2)

    guardar_grafica("06_ganadores_elecciones.png")

    print("\nGANADORES POR ELECCIÓN")
    print(df_ganadores.to_string(index=False))

else:
    print("No se encontró resultados_elecciones.csv")


# 10. ANÁLISIS DEMOGRÁFICO

ARCHIVO_DEMOGRAFIA = CARPETA / "demografia_votantes.csv"

if ARCHIVO_DEMOGRAFIA.exists():

    demografia = pd.read_csv(ARCHIVO_DEMOGRAFIA)

    demografia["Voto"] = (
        demografia["Voto"]
        .astype(str)
        .str.strip()
        .str.lower()
        .replace({"sí": "si"})
    )

    votaron = demografia[
        demografia["Voto"] == "si"
    ]

    # Votantes atendidos por género

    genero = votaron["Genero"].value_counts()

    plt.figure(figsize=(8, 6))

    barras = plt.bar(
        genero.index,
        genero.values,
        color=["steelblue", "mediumpurple"][:len(genero)]
    )

    plt.bar_label(barras, padding=3)

    plt.title(
        "Votantes que emitieron su voto por género",
        fontsize=14,
        fontweight="bold"
    )

    plt.ylabel("Número de votantes")
    plt.ylim(0, max(1, genero.max() * 1.2) if not genero.empty else 1)
    plt.grid(axis="y", alpha=0.2)

    guardar_grafica("07_atendidos_genero.png")


    # 11. VOTANTES ATENDIDOS POR GRUPO DE EDAD

    orden_edades = [
        "18-29",
        "30-44",
        "45-64",
        "65+"
    ]

    edades = (
        votaron["Grupo_edad"]
        .value_counts()
        .reindex(orden_edades, fill_value=0)
    )

    plt.figure(figsize=(9, 6))

    barras = plt.bar(
        edades.index,
        edades.values,
        color=[
            "#60A5FA",
            "#34D399",
            "#FBBF24",
            "#A78BFA"
        ]
    )

    plt.bar_label(barras, padding=3)

    plt.title(
        "Votantes que emitieron su voto por grupo de edad",
        fontsize=14,
        fontweight="bold"
    )

    plt.xlabel("Grupo de edad")
    plt.ylabel("Número de votantes")
    plt.ylim(0, max(1, edades.max() * 1.2))
    plt.grid(axis="y", alpha=0.2)

    guardar_grafica("08_atendidos_edad.png")


    # 12. PARTICIPACIÓN DE LOS AGENTES SIMULADOS

    total_votantes = len(demografia)
    total_votaron = len(votaron)

    total_no_votaron = (
        demografia["Voto"] == "no"
    ).sum()

    total_sin_clasificar = (
        total_votantes
        - total_votaron
        - total_no_votaron
    )

    participacion = (
        total_votaron / total_votantes * 100
        if total_votantes > 0 else 0
    )

    plt.figure(figsize=(8, 7))

    if total_votantes > 0:

        cantidades = [
            total_votaron,
            total_no_votaron,
            total_sin_clasificar
        ]

        etiquetas = [
            "Emitieron su voto",
            "No emitieron su voto",
            "Sin clasificar"
        ]

        colores = [
            "seagreen",
            "lightcoral",
            "gray"
        ]

        activos = [
            (n, e, c)
            for n, e, c in zip(
                cantidades, etiquetas, colores
            )
            if n > 0
        ]

        plt.pie(
            [a[0] for a in activos],
            labels=[a[1] for a in activos],
            colors=[a[2] for a in activos],
            autopct="%1.1f%%",
            startangle=90,
            wedgeprops={"width": 0.45}
        )

        plt.text(
            0, 0,
            f"{total_votantes}\nagentes",
            ha="center",
            va="center",
            fontsize=15,
            fontweight="bold"
        )

    else:
        plt.text(0.5, 0.5, "Sin datos", ha="center")

    plt.title(
        "Participación de los votantes simulados",
        fontsize=14,
        fontweight="bold"
    )

    guardar_grafica("09_participacion.png")


    # 13. PARTICIPACIÓN POR GRUPO DE EDAD

    participacion_edad = pd.crosstab(
        demografia["Grupo_edad"],
        demografia["Voto"],
        normalize="index"
    ) * 100

    participacion_edad = (
        participacion_edad
        .reindex(orden_edades)
        .dropna(how="all")
        .fillna(0)
    )

    participacion_edad = participacion_edad.reindex(
        columns=["si", "no"],
        fill_value=0
    )

    if not participacion_edad.empty:

        participacion_edad.plot(
            kind="bar",
            stacked=True,
            figsize=(10, 6),
            color=["seagreen", "lightcoral"]
        )

        plt.title(
            "Participación electoral por grupo de edad",
            fontsize=14,
            fontweight="bold"
        )

        plt.xlabel("Grupo de edad")
        plt.ylabel("Porcentaje de agentes")
        plt.xticks(rotation=0)
        plt.ylim(0, 100)
        plt.legend(["Votaron", "No votaron"])
        plt.grid(axis="y", alpha=0.2)

        guardar_grafica("10_participacion_edad.png")

    print("\nRESUMEN DEMOGRÁFICO")
    print(f"Total de agentes: {total_votantes}")
    print(f"Emitieron su voto: {total_votaron}")
    print(f"No votaron: {total_no_votaron}")
    print(f"Participación simulada: {participacion:.2f}%")

else:
    print("No se encontró demografia_votantes.csv")


# 14. LLEGADAS DE VOTANTES POR HORA

ARCHIVO_VOTANTES = CARPETA / "votantes.csv"
ARCHIVO_ETAPAS = CARPETA / "etapas.csv"

if ARCHIVO_VOTANTES.exists():

    votantes = pd.read_csv(ARCHIVO_VOTANTES)

    votantes["Hora"] = pd.to_datetime(
        votantes["Hora_llegada"],
        format="%H:%M",
        errors="coerce"
    ).dt.hour

    llegadas = (
        votantes.groupby("Hora")
        .size()
        .reindex(range(7, 19), fill_value=0)
    )

    plt.figure(figsize=(12, 6))

    barras = plt.bar(
        [f"{hora:02d}:00" for hora in llegadas.index],
        llegadas.values,
        color="steelblue",
        edgecolor="black",
        alpha=0.85
    )

    for barra in barras:
        cantidad = barra.get_height()

        if cantidad > 0:
            plt.text(
                barra.get_x() + barra.get_width() / 2,
                cantidad + 0.3,
                str(int(cantidad)),
                ha="center",
                fontweight="bold"
            )

    plt.title(
        "Llegadas de votantes por hora",
        fontsize=14,
        fontweight="bold"
    )

    plt.xlabel("Hora del día")
    plt.ylabel("Número de votantes")
    plt.xticks(rotation=45)
    plt.ylim(0, max(llegadas.max() * 1.15, 1))
    plt.grid(axis="y", alpha=0.2)

    guardar_grafica("11_llegadas_por_hora.png")

    print("\nRESUMEN DE LLEGADAS")
    print(f"Total de llegadas: {llegadas.sum()}")
    print(f"Hora de mayor llegada: {llegadas.idxmax():02d}:00")
    print(f"Votantes en hora pico: {llegadas.max()}")

else:
    print("No se encontró votantes.csv")


# 15. DURACIÓN DE LAS ETAPAS ELECTORALES

if ARCHIVO_ETAPAS.exists():

    etapas = pd.read_csv(ARCHIVO_ETAPAS)

    nombres_etapas = {
        "Instalacion": "Instalación",
        "Votacion": "Votación",
        "Escrutinio": "Escrutinio",
        "Acta": "Firma del acta",
        "PREP": "Traslado y PREP"
    }

    etapas["Nombre"] = etapas["Etapa"].replace(
        nombres_etapas
    )

    colores = [
        "steelblue",
        "seagreen",
        "darkorange",
        "mediumpurple",
        "slategray"
    ]

    plt.figure(figsize=(12, 6))

    barras = plt.barh(
        etapas["Nombre"],
        etapas["Duracion_min"],
        color=colores,
        edgecolor="black",
        alpha=0.85
    )

    for barra, duracion in zip(
        barras, etapas["Duracion_min"]
    ):
        plt.text(
            barra.get_width() + 5,
            barra.get_y() + barra.get_height() / 2,
            f"{duracion:.2f} min",
            va="center",
            fontweight="bold"
        )

    plt.gca().invert_yaxis()

    plt.title(
        "Duración de las etapas de la jornada electoral",
        fontsize=14,
        fontweight="bold"
    )

    plt.xlabel("Duración en minutos")
    plt.ylabel("Etapa electoral")
    plt.xlim(0, etapas["Duracion_min"].max() * 1.25)
    plt.grid(axis="x", alpha=0.2)

    guardar_grafica("12_duracion_etapas.png")

    print("\nRESUMEN DE ETAPAS")

    for _, etapa in etapas.iterrows():
        print(
            f"{etapa['Nombre']}: "
            f"{etapa['Hora_inicio']} - "
            f"{etapa['Hora_fin']} | "
            f"{etapa['Duracion_min']:.2f} min"
        )

    print(
        f"Duración total de la jornada: "
        f"{etapas['Duracion_min'].sum():.2f} min"
    )

else:
    print("No se encontró etapas.csv")


print("\nGeneración de gráficas finalizada.")