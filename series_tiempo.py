import json
from pathlib import Path

import numpy as np
import pandas as pd
import matplotlib.pyplot as plt
import argparse


# 1. Configuracion general

CARPETA = Path(__file__).resolve().parent
CARPETA_GRAFICAS = CARPETA / "graficas"

parser = argparse.ArgumentParser()

parser.add_argument(
    "--modo",
    choices=["demo", "jornada"],
    default="demo"
)

args = parser.parse_args()

MODO = args.modo

ARCHIVO_VOTANTES = (
    CARPETA / f"votantes_{MODO}_seed3.csv"
)

ARCHIVO_EVENTOS = (
    CARPETA
    / "Unity"
    / "SimulacionElectoral"
    / "Assets"
    / "Datos"
    / f"eventos_unity_{MODO}_seed3.json"
)

INTERVALO = 15
ALPHA = 0.3
VENTANA = 3

PARTIDOS = {
    "PTA": "Partido del Taco",
    "MT": "Movimiento Tapatío",
    "AJV": "Alianza Jalisco Verde",
    "FN": "Frente Nopal"
}

COLORES = {
    "Tendencia": "#D97757",
    "Promedio simple": "#7297C4",
    "Promedio móvil": "#81AD91",
    "Suavización exponencial": "#A18BC5"
}


# 2. Cargar los datos de votantes

def cargar_votantes():

    if not ARCHIVO_VOTANTES.exists():
        print("No se encontró votantes.csv.")
        print("Ejecuta primero modelo_electoral.py.")
        return None

    df = pd.read_csv(
        ARCHIVO_VOTANTES,
        encoding="utf-8-sig"
    )

    columnas = [
        "Voto",
        "Salida_min",
        "Partido_presidencia"
    ]

    faltantes = [
        columna for columna in columnas
        if columna not in df.columns
    ]

    if faltantes:
        print("El CSV todavía no contiene todas las columnas.")
        print("Columnas faltantes:", ", ".join(faltantes))
        print("Se requiere la versión actualizada del modelo.")
        return None

    # Conservar a quienes emitieron su voto,
    # incluso si posteriormente se perdió su boleta.

    df = df[
        df["Voto"].astype(str).str.strip().str.lower()
        .isin(["si", "sí"])
    ].copy()

    df["Salida_min"] = pd.to_numeric(
        df["Salida_min"],
        errors="coerce"
    )

    df["Partido_presidencia"] = (
        df["Partido_presidencia"]
        .astype(str)
        .str.strip()
    )

    df = df.dropna(subset=["Salida_min"])

    df = df[df["Salida_min"] >= 0]

    return df


# 3. Construir las series de tiempo

def construir_series(df):

    # Seleccionar los dos partidos individuales
    # con mayor cantidad de votos emitidos.

    conteo = (
        df[df["Partido_presidencia"].isin(PARTIDOS)]
        ["Partido_presidencia"]
        .value_counts()
    )

    principales = conteo.head(2).index.tolist()

    if len(principales) < 2:
        print("No hay suficientes partidos para comparar.")
        return None, None

    # El minuto cero corresponde a las 07:30.
    # Cada voto se asigna al final de su bloque.

    df = df.copy()

    df["Bloque"] = (
        np.floor(df["Salida_min"] / INTERVALO) + 1
    ).astype(int) * INTERVALO

    # Jornada ordinaria hasta las 18:00.
    # Se amplía si existen votantes atendidos después.

    fin = max(
        630,
        int(df["Bloque"].max())
    )

    bloques = np.arange(
        0,
        fin + INTERVALO,
        INTERVALO
    )

    series = {}

    for partido in principales:

        votos_intervalo = (
            df[df["Partido_presidencia"] == partido]
            .groupby("Bloque")
            .size()
            .reindex(bloques, fill_value=0)
        )

        series[partido] = votos_intervalo.cumsum()

    return bloques, series


# 4. Metodos de pronostico

def calcular_pronosticos(serie):

    y = pd.Series(
        serie.to_numpy(),
        index=serie.index,
        dtype=float
    )

    pronosticos = pd.DataFrame(index=y.index)

    pronosticos["Real"] = y

    # Metodo 1: Tendencia

    pronosticos["Tendencia"] = (
        2 * y.shift(1) - y.shift(2)
    )

    # Metodo 2: Promedio simple

    pronosticos["Promedio simple"] = (
        y.expanding().mean().shift(1)
    )

    # Metodo 3: Promedio movil de orden 3

    pronosticos["Promedio móvil"] = (
        y.rolling(window=VENTANA).mean().shift(1)
    )

    # Metodo 4: Suavizacion exponencial

    pronosticos["Suavización exponencial"] = (
        y.ewm(
            alpha=ALPHA,
            adjust=False
        ).mean().shift(1)
    )

    return pronosticos


# 5. Calcular el error absoluto medio

def calcular_mae(pronosticos, partido):

    resultados = []

    # Utilizar los mismos periodos para los
    # cuatro metodos de pronostico.

    datos_validos = pronosticos.dropna()

    if datos_validos.empty:
        return resultados

    for metodo in COLORES:

        error = np.mean(
            np.abs(
                datos_validos["Real"]
                - datos_validos[metodo]
            )
        )

        resultados.append({
            "Partido": partido,
            "Metodo": metodo,
            "MAE": round(float(error), 4),
            "Periodos_evaluados": len(datos_validos)
        })

    return resultados


# 6. Cargar eventos extraordinarios

def cargar_eventos():

    if not ARCHIVO_EVENTOS.exists():
        print(f"Aviso: no se encontró {ARCHIVO_EVENTOS.name}.")
        return []

    with open(
        ARCHIVO_EVENTOS,
        "r",
        encoding="utf-8-sig"
    ) as archivo:

        eventos = json.load(archivo)

    tipos = {
        "lluvia": ("Lluvia", "#7297C4"),
        "ataque": ("Ataque Minions", "#D6A16D"),
        "ataque minions": ("Ataque Minions", "#D6A16D"),
        "tornado": ("Tornado", "#B85C5C")
    }

    seleccionados = []

    for evento in eventos:

        tipo = str(evento.get("tipo", "")).strip().lower()

        if tipo in tipos:

            nombre, color = tipos[tipo]

            seleccionados.append({
                "tipo": nombre,
                "minuto": float(evento["t_min"]),
                "color": color
            })

    print("\nEVENTOS EXTRAORDINARIOS DETECTADOS")
    print("=" * 55)

    for evento in seleccionados:
        print(
            f"{formato_hora(evento['minuto'])} "
            f"- {evento['tipo']}"
        )

    return seleccionados

# 7. Convertir minutos de simulacion a hora

def formato_hora(minuto):

    minutos_totales = 7 * 60 + 30 + int(minuto)

    horas = minutos_totales // 60
    minutos = minutos_totales % 60

    return f"{horas:02d}:{minutos:02d}"


# 8. Generar la grafica de series de tiempo

def generar_grafica(bloques, series, eventos):

    fig, axes = plt.subplots(
        2, 1,
        figsize=(15, 11),
        sharex=True
    )

    fig.suptitle(
        f"Series de tiempo y pronósticos electorales - Modo {MODO}",
        fontsize=17,
        fontweight="bold"
    )

    errores = []

    for ax, (partido, serie) in zip(
        axes,
        series.items()
    ):

        pronosticos = calcular_pronosticos(serie)

        errores.extend(
            calcular_mae(pronosticos, partido)
        )

        # Serie observada

        ax.plot(
            bloques,
            pronosticos["Real"],
            color="#263238",
            linewidth=2.8,
            marker="o",
            markersize=3,
            label="Votos acumulados observados"
        )

        # Series pronosticadas

        for metodo, color in COLORES.items():

            ax.plot(
                bloques,
                pronosticos[metodo],
                color=color,
                linewidth=1.7,
                linestyle="--",
                label=metodo
            )

        # Marcar los eventos extraordinarios

        eventos_marcados = set()

        for evento in eventos:

            if evento["minuto"] > bloques[-1]:
                continue

            tipo = evento["tipo"]

            etiqueta = (
                tipo
                if tipo not in eventos_marcados
                else "_nolegend_"
            )

            ax.axvline(
                evento["minuto"],
                color=evento["color"],
                linestyle=":",
                linewidth=1.8,
                alpha=0.8,
                label=etiqueta
            )

            eventos_marcados.add(tipo)

        ax.set_title(
            f"{PARTIDOS[partido]} ({partido})",
            fontsize=13,
            fontweight="bold"
        )

        ax.set_ylabel("Votos acumulados")

        ax.grid(alpha=0.2)

        ax.legend(
            fontsize=8,
            loc="best",
            ncol=2
        )

    marcas = np.arange(
        0,
        bloques[-1] + 1,
        60
    )

    axes[-1].set_xticks(marcas)

    axes[-1].set_xticklabels(
        [formato_hora(m) for m in marcas],
        rotation=45
    )

    axes[-1].set_xlabel("Hora de la jornada electoral")

    axes[-1].set_xlim(0, bloques[-1])

    fig.text(
        0.5,
        0.02,
        "Intervalos de 15 minutos | "
        "Promedio móvil: n = 3 | "
        "Suavización exponencial: alpha = 0.3",
        ha="center",
        fontsize=10
    )

    plt.tight_layout(rect=[0, 0.05, 1, 0.95])

    archivo = (
        CARPETA_GRAFICAS
        / f"13_series_tiempo_{MODO}.png"
    )
    plt.savefig(
        archivo,
        dpi=300,
        bbox_inches="tight"
    )

    plt.close(fig)

    return errores, archivo


# 9. Exportar los errores

def exportar_errores(errores):

    df = pd.DataFrame(errores)

    df = df.sort_values(
        ["Partido", "MAE"]
    )

    archivo = (
        CARPETA_GRAFICAS
        / f"errores_pronosticos_{MODO}.csv"
    )

    df.to_csv(
        archivo,
        index=False,
        encoding="utf-8-sig"
    )

    print("\nERRORES DE PRONÓSTICO (MAE)")
    print("=" * 55)

    print(df.to_string(index=False))

    print("\nMEJOR MÉTODO POR PARTIDO")
    print("=" * 55)

    for partido, grupo in df.groupby("Partido"):

        mejor = grupo["MAE"].min()

        metodos = grupo.loc[
            grupo["MAE"] == mejor,
            "Metodo"
        ].tolist()

        print(
            f"{partido}: {', '.join(metodos)} "
            f"| MAE = {mejor:.4f}"
        )

    print("\nMEJOR MÉTODO EN PROMEDIO")
    print("=" * 55)

    promedio = (
        df.groupby("Metodo")["MAE"]
        .mean()
        .sort_values()
    )

    print(promedio.to_string())

    print(f"\nTabla guardada en: {archivo}")


# 10. Ejecucion principal

def main():

    df = cargar_votantes()

    if df is None:
        return

    if df.empty:
        print("No se encontraron votos válidos para el análisis.")
        return

    bloques, series = construir_series(df)

    if series is None:
        return

    CARPETA_GRAFICAS.mkdir(exist_ok=True)

    eventos = cargar_eventos()

    print("\nANÁLISIS DE SERIES DE TIEMPO")
    print("=" * 55)

    print(f"Votantes que emitieron su voto: {len(df)}")
    print(f"Intervalo de análisis: {INTERVALO} minutos")

    print("\nPARTIDOS PRINCIPALES")

    for partido, serie in series.items():

        print(
            f"{PARTIDOS[partido]} ({partido}): "
            f"{int(serie.iloc[-1])} votos"
        )

    errores, archivo = generar_grafica(
        bloques,
        series,
        eventos
    )

    exportar_errores(errores)

    print(f"\nGráfica guardada en: {archivo}")
    print("\nAnálisis finalizado correctamente.")


if __name__ == "__main__":
    main()