using UnityEngine;

public enum EstadoVotante
{
    Llegando,
    EnFila,
    Verificando,
    EsperandoMampara,
    EnMampara,
    EnUrna,
    Voto,
    Rechazado,
    Abandono,
    Retirado,
    Evacuado,
    Funcionario
}

public static class ColoresEstado
{
    public static Color De(EstadoVotante estado)
    {
        switch (estado)
        {
            case EstadoVotante.Llegando:         return new Color(0.80f, 0.80f, 0.80f);
            case EstadoVotante.EnFila:           return new Color(1.00f, 0.85f, 0.10f);
            case EstadoVotante.Verificando:      return new Color(0.15f, 0.45f, 1.00f);
            case EstadoVotante.EsperandoMampara: return new Color(0.40f, 0.90f, 1.00f);
            case EstadoVotante.EnMampara:        return new Color(0.60f, 0.30f, 0.90f);
            case EstadoVotante.EnUrna:           return new Color(1.00f, 0.55f, 0.10f);
            case EstadoVotante.Voto:             return new Color(0.15f, 0.80f, 0.30f);
            case EstadoVotante.Rechazado:        return new Color(1.00f, 0.30f, 0.80f);
            case EstadoVotante.Abandono:         return new Color(0.90f, 0.10f, 0.10f);
            case EstadoVotante.Retirado:         return new Color(0.35f, 0.05f, 0.05f);
            case EstadoVotante.Evacuado:         return new Color(1.00f, 1.00f, 1.00f);
            case EstadoVotante.Funcionario:      return new Color(0.25f, 0.25f, 0.25f);
            default:                             return Color.black;
        }
    }

    public static string Nombre(EstadoVotante estado)
    {
        switch (estado)
        {
            case EstadoVotante.Llegando:         return "Llegando";
            case EstadoVotante.EnFila:           return "En fila";
            case EstadoVotante.Verificando:      return "Verificando credencial";
            case EstadoVotante.EsperandoMampara: return "Esperando mampara";
            case EstadoVotante.EnMampara:        return "En mampara";
            case EstadoVotante.EnUrna:           return "Depositando en urna";
            case EstadoVotante.Voto:             return "Votó y sale";
            case EstadoVotante.Rechazado:        return "Rechazado (credencial)";
            case EstadoVotante.Abandono:         return "Se va sin votar";
            case EstadoVotante.Retirado:         return "Retirado por pelea";
            case EstadoVotante.Evacuado:         return "Evacuado";
            case EstadoVotante.Funcionario:      return "Tomado como funcionario";
            default:                             return estado.ToString();
        }
    }
}
