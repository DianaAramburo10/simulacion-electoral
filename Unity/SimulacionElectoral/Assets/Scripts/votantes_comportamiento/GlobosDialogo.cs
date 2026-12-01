using System.Collections.Generic;
using UnityEngine;

public class GlobosDialogo : MonoBehaviour
{
    public static GlobosDialogo Instancia { get; private set; }

    public float segundos = 2.5f;
    public float separacion = 1.2f;
    public float atrasoMaximo = 4f;
    public int maximo = 10;
    public int tamanoLetra = 14;

    class Globo
    {
        public object clave;
        public Transform objetivo;
        public bool teniaObjetivo;
        public Vector3 posicion;
        public float altura;
        public string texto;
        public Color color;
        public float desde, hasta;
    }

    readonly List<Globo> globos = new List<Globo>();
    readonly Dictionary<object, float> libre = new Dictionary<object, float>();
    readonly HashSet<object> dibujados = new HashSet<object>();
    GUIStyle estilo;

    void Awake() => Instancia = this;

    public static void Mostrar(Transform objetivo, Vector3 posicion, float altura, string texto, Color color)
    {
        var g = Instancia;
        if (g == null || string.IsNullOrEmpty(texto)) return;

        object clave = objetivo != null ? (object)objetivo : posicion;
        float ahora = Time.time;

        foreach (var b in g.globos)
            if (Equals(b.clave, clave) && b.texto == texto && b.hasta > ahora)
            {
                b.hasta = Mathf.Max(b.hasta, ahora + g.segundos);
                return;
            }

        float desde = ahora;
        if (g.libre.TryGetValue(clave, out var l) && l > ahora) desde = l;
        if (desde - ahora > g.atrasoMaximo) return;
        g.libre[clave] = desde + g.separacion;

        g.globos.Add(new Globo
        {
            clave = clave,
            objetivo = objetivo,
            teniaObjetivo = objetivo != null,
            posicion = posicion,
            altura = altura,
            texto = texto,
            color = color,
            desde = desde,
            hasta = desde + g.segundos
        });
        while (g.globos.Count > g.maximo) g.globos.RemoveAt(0);
    }

    void OnGUI()
    {
        var camara = Camera.main;
        if (camara == null) return;

        if (estilo == null)
        {
            estilo = new GUIStyle(GUI.skin.label)
            {
                fontSize = tamanoLetra,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 3, 3)
            };
            estilo.normal.textColor = Color.white;
        }

        float ahora = Time.time;
        globos.RemoveAll(g => ahora > g.hasta ||
                              (g.teniaObjetivo && (g.objetivo == null || !g.objetivo.gameObject.activeInHierarchy)));

        dibujados.Clear();
        for (int i = globos.Count - 1; i >= 0; i--)
        {
            var g = globos[i];
            if (g.desde > ahora || !dibujados.Add(g.clave)) continue;

            Vector3 mundo = (g.teniaObjetivo ? g.objetivo.position : g.posicion) + Vector3.up * g.altura;
            Vector3 p = camara.WorldToScreenPoint(mundo);
            if (p.z < 0f) continue;

            var contenido = new GUIContent(g.texto);
            float ancho = Mathf.Min(220f, estilo.CalcSize(contenido).x + 4f);
            float alto = estilo.CalcHeight(contenido, ancho);
            var rect = new Rect(p.x - ancho / 2f, Screen.height - p.y - alto - 8f, ancho, alto);
            var pico = new Rect(p.x - 4f, rect.yMax, 8f, 8f);

            Color antes = GUI.color;
            GUI.color = new Color(g.color.r, g.color.g, g.color.b, 0.92f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.DrawTexture(pico, Texture2D.whiteTexture);
            GUI.color = antes;
            GUI.Label(rect, contenido, estilo);
        }
    }
}
