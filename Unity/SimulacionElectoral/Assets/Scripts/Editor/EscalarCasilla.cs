#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

// Menú: Casilla > Escalar distribución. Agranda el espacio sin cambiar el tamaño de muebles ni personas.
// Córrelo UNA sola vez (si te equivocas, Ctrl+Z).
public class EscalarCasilla : ScriptableWizard
{
    public float factor = 1.5f;

    [MenuItem("Casilla/Escalar distribución")]
    static void Abrir() => DisplayWizard<EscalarCasilla>("Escalar casilla", "Escalar");

    void OnWizardCreate()
    {
        var casilla = GameObject.Find("Casilla").transform;
        var mesa = GameObject.Find("Mesa_Funcionarios").transform.position;
        // la mesa, sus sillas y su gente se mueven juntas para no separarse de la mesa
        var delta = new Vector3(mesa.x, 0f, mesa.z) * (factor - 1f);

        Undo.RecordObject(casilla, "Escalar casilla");
        casilla.localScale = Escalar(casilla.localScale);

        foreach (var grupo in new[] { "Mobiliario", "Puntos", "Funcionarios" })
            foreach (Transform t in GameObject.Find(grupo).transform)
            {
                if (t.name.StartsWith("Puerta_Casa") || t.name.StartsWith("Cruce_Calle")) continue; // son del barrio
                Undo.RecordObject(t, "Escalar casilla");
                if (grupo == "Funcionarios" || EnMesa(t.name)) t.position += delta;
                else t.position = Escalar(t.position);
                if (t.name == "Toldo" || t.name == "Banderines" || t.name == "Unifila")
                    t.localScale = Escalar(t.localScale);
            }
        Debug.Log($"Casilla escalada x{factor}. Ahora vuelve a hornear el NavMesh.");
    }

    Vector3 Escalar(Vector3 v) => new Vector3(v.x * factor, v.y, v.z * factor);

    static bool EnMesa(string n) =>
        n.StartsWith("Mesa_Funcionarios") || n.StartsWith("Silla") || n.StartsWith("Papeleria") ||
        n.StartsWith("Verificador_") || n.StartsWith("Funcionario_");
}
#endif
