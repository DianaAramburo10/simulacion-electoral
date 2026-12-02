import random
import math
from pathlib import Path

import numpy as np
import matplotlib.pyplot as plt


# Configuracion general
SEMILLA = 3
N_MUESTRAS = 1000

rng = random.Random(SEMILLA)

CARPETA = Path(__file__).resolve().parent / "graficas"
CARPETA.mkdir(exist_ok=True)


# 1. Distribucion uniforme
# Combatividad de los representantes

a = 0.1
b = 0.5

muestras_uniforme = [
    rng.uniform(a, b)
    for _ in range(N_MUESTRAS)
]

x_uniforme = np.linspace(0, 0.6, 500)

y_uniforme = np.where(
    (x_uniforme >= a) & (x_uniforme <= b),
    1 / (b - a),
    0
)


# 2. Distribucion normal
# Tiempo inicial del escrutinio

mu = 10
sigma = 3

muestras_normal = [
    rng.gauss(mu, sigma)
    for _ in range(N_MUESTRAS)
]

x_normal = np.linspace(
    mu - 4 * sigma,
    mu + 4 * sigma,
    500
)

y_normal = (
    1 / (sigma * np.sqrt(2 * np.pi))
) * np.exp(
    -0.5 * ((x_normal - mu) / sigma) ** 2
)


# 3. Distribucion Gamma
# Tiempo de votacion en mampara

k = 4
theta = 40

muestras_gamma = [
    rng.gammavariate(k, theta)
    for _ in range(N_MUESTRAS)
]

x_gamma = np.linspace(
    0,
    max(500, max(muestras_gamma)),
    500
)

y_gamma = (
    x_gamma ** (k - 1)
    * np.exp(-x_gamma / theta)
) / (
    math.gamma(k) * theta ** k
)


# 4. Distribucion Beta
# Preferencia electoral del PTA en Presidencia

p = 0.38
concentracion = 300

alpha = concentracion * p
beta = concentracion * (1 - p)

muestras_beta = [
    rng.betavariate(alpha, beta)
    for _ in range(N_MUESTRAS)
]

x_beta = np.linspace(0.001, 0.999, 1000)

# Funcion Beta calculada mediante logaritmos
# para evitar desbordamientos numericos

log_beta = (
    math.lgamma(alpha)
    + math.lgamma(beta)
    - math.lgamma(alpha + beta)
)

y_beta = np.exp(
    (alpha - 1) * np.log(x_beta)
    + (beta - 1) * np.log(1 - x_beta)
    - log_beta
)


# 5. Generacion de las graficas

fig, axes = plt.subplots(
    2, 2,
    figsize=(14, 10)
)

fig.suptitle(
    "Distribuciones de probabilidad del modelo electoral",
    fontsize=17,
    fontweight="bold"
)

distribuciones = [
    (
        axes[0, 0],
        muestras_uniforme,
        x_uniforme,
        y_uniforme,
        "Uniforme (a = 0.1, b = 0.5)",
        "Combatividad del representante",
        "#7297C4"
    ),
    (
        axes[0, 1],
        muestras_normal,
        x_normal,
        y_normal,
        "Normal (mu = 10, sigma = 3)",
        "Tiempo inicial del escrutinio (min)",
        "#81AD91"
    ),
    (
        axes[1, 0],
        muestras_gamma,
        x_gamma,
        y_gamma,
        "Gamma (k = 4, theta = 40)",
        "Tiempo de votación (segundos)",
        "#D6A16D"
    ),
    (
        axes[1, 1],
        muestras_beta,
        x_beta,
        y_beta,
        f"Beta (alpha = {alpha:.0f}, beta = {beta:.0f})",
        "Proporción de preferencia electoral del PTA",
        "#A18BC5"
    )
]

for ax, muestras, x, y, titulo, etiqueta, color in distribuciones:

    ax.hist(
        muestras,
        bins=30,
        density=True,
        color=color,
        alpha=0.65,
        edgecolor="white",
        label="1,000 muestras"
    )

    ax.plot(
        x,
        y,
        color="#263238",
        linewidth=2,
        label="Densidad teórica"
    )

    ax.set_title(
        titulo,
        fontsize=13,
        fontweight="bold"
    )

    ax.set_xlabel(etiqueta)
    ax.set_ylabel("Densidad de probabilidad")

    ax.grid(
        axis="y",
        alpha=0.2
    )

    ax.legend(fontsize=9)


# Limites para facilitar la interpretacion

axes[0, 0].set_xlim(0, 0.6)

axes[1, 1].set_xlim(
    max(0, min(muestras_beta) - 0.03),
    min(1, max(muestras_beta) + 0.03)
)

fig.text(
    0.5,
    0.02,
    "Muestras independientes del modelo electoral | "
    "Semilla: 3 | 1,000 muestras por distribución",
    ha="center",
    fontsize=10
)

plt.tight_layout(rect=[0, 0.05, 1, 0.94])

archivo = CARPETA / "14_densidades.png"

plt.savefig(
    archivo,
    dpi=300,
    bbox_inches="tight"
)

plt.close(fig)


# 6. Resumen de resultados

print("\nDISTRIBUCIONES DE PROBABILIDAD")
print("=" * 45)

print(f"Muestras por distribución: {N_MUESTRAS}")
print(f"Semilla: {SEMILLA}")

print("\nMedia teórica | Media de las muestras")

print(
    f"Uniforme: {(a + b) / 2:.4f} | "
    f"{np.mean(muestras_uniforme):.4f}"
)

print(
    f"Normal: {mu:.4f} | "
    f"{np.mean(muestras_normal):.4f}"
)

print(
    f"Gamma: {k * theta:.4f} | "
    f"{np.mean(muestras_gamma):.4f}"
)

print(
    f"Beta: {alpha / (alpha + beta):.4f} | "
    f"{np.mean(muestras_beta):.4f}"
)

print(f"\nGráfica guardada en: {archivo}")