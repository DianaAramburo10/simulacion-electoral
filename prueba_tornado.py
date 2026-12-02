
from modelo_electoral import ModeloElectoral

# Crear el modelo de demostración
modelo = ModeloElectoral(
    modo="demo",
    seed=3
)

# Forzar que el presidente no pueda reubicar
# la casilla. Solo para esta prueba.
modelo.presidente.decidir_reubicar = lambda: False

# Ejecutar la simulación
while modelo.running:
    modelo.step()

# Mostrar y exportar los resultados
modelo.resultados_finales()

# Exportar las métricas de Mesa
modelo.datacollector.get_model_vars_dataframe().to_csv(
    "metricas_mesa.csv",
    index=False
)

# Validaciones automáticas
assert modelo.casilla.hubo_tornado
assert modelo.casilla.suspendida_definitiva
assert not modelo.casilla.robada
assert modelo.casilla.inicio_escrutinio is not None
assert modelo.casilla.fin_acta is not None
assert modelo.casilla.estado_prep == "Transmitida"

assert (
    modelo.casilla.hora_cierre
    <= modelo.casilla.inicio_escrutinio
    <= modelo.casilla.fin_escrutinio
    <= modelo.casilla.inicio_acta
    <= modelo.casilla.fin_acta
    <= modelo.casilla.hora_prep
)

for eleccion, conteo in modelo.casilla.resultados.items():

    assert sum(conteo.values()) == len(
        modelo.casilla.urna[eleccion]
    )

print("\nPRUEBA EXITOSA: TORNADO SIN REUBICACION")
