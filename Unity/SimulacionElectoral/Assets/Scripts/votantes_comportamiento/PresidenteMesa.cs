using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PresidenteMesa : MonoBehaviour
{
    public float segundosEnLaPelea = 2.5f;
    public float segundosProtegiendo = 8f;
    public float prisa = 1.6f;
    public string frase = "¡Calma! Respeten la fila";
    public Color colorFrase = new Color(0.9f, 0.5f, 0.1f);

    public bool Ocupado { get; private set; }

    ReproductorEventos rep;
    Vector3 inicio, salida;
    Quaternion giro;
    float desfase;
    bool listo;

    public void Preparar(ReproductorEventos r)
    {
        rep = r;
        inicio = transform.position;
        giro = transform.rotation;
        listo = BuscarSalida(out salida);
        if (listo)
        {
            desfase = inicio.y - salida.y;
            Debug.Log($"[Persona 5] {name} sale de la mesa por {salida}.");
        }
        else
            Debug.LogWarning($"[Persona 5] No hay NavMesh cerca de {name} ({inicio}): no podrá levantarse de la mesa.");
    }

    bool BuscarSalida(out Vector3 punto)
    {
        punto = inicio;
        var candidatos = new List<(float costo, Vector3 p)>();
        for (float dx = -4f; dx <= 4.01f; dx += 0.25f)
            for (float dz = -1f; dz <= 2.51f; dz += 0.25f)
            {
                Vector3 c = inicio + new Vector3(dx, 0f, dz);
                if (!NavMesh.SamplePosition(c, out var hit, 0.8f, NavMesh.AllAreas)) continue;
                Vector3 plano = hit.position - c;
                plano.y = 0f;
                if (plano.sqrMagnitude > 0.04f) continue;
                if (Mathf.Abs(hit.position.y - inicio.y) > 0.6f) continue;
                float costo = Mathf.Abs(dx) + Mathf.Abs(dz) + (dz > 0.3f ? 3f : 0f);
                candidatos.Add((costo, hit.position));
            }
        candidatos.Sort((a, b) => a.costo.CompareTo(b.costo));

        Vector3 entrada = rep.Puntos.entrada != null ? rep.Puntos.entrada.position : rep.Puntos.salida.position;
        var camino = new NavMeshPath();
        foreach (var c in candidatos)
            if (NavMesh.CalculatePath(c.p, entrada, NavMesh.AllAreas, camino) && camino.status == NavMeshPathStatus.PathComplete)
            {
                punto = c.p;
                return true;
            }
        return false;
    }

    public void Intervenir(Vector3 pelea)
    {
        if (!listo || Ocupado)
        {
            GlobosDialogo.Mostrar(transform, Vector3.zero, 2.1f, frase, colorFrase);
            return;
        }
        Vector3 destino = pelea + Vector3.forward * 0.9f;
        StartCoroutine(IrYVolver(destino, pelea, frase, segundosEnLaPelea));
    }

    public void Proteger(Vector3 lugar, Vector3 mirarHacia, string texto)
    {
        if (!listo || Ocupado || !gameObject.activeInHierarchy) return;
        StartCoroutine(IrYVolver(lugar, mirarHacia, texto, segundosProtegiendo));
    }

    public void Ausentar()
    {
        StopAllCoroutines();
        Ocupado = false;
        transform.SetPositionAndRotation(inicio, giro);
        gameObject.SetActive(false);
    }

    public void LlegarComoSuplente(Vector3 calle, string texto)
    {
        gameObject.SetActive(true);
        if (!listo)
        {
            transform.SetPositionAndRotation(inicio, giro);
            GlobosDialogo.Mostrar(transform, Vector3.zero, 2.1f, texto, colorFrase);
            return;
        }
        if (NavMesh.SamplePosition(calle, out var h, 3f, NavMesh.AllAreas)) calle = h.position;
        transform.position = calle + Vector3.up * desfase;
        StartCoroutine(Llegar(texto));
    }

    IEnumerator Llegar(string texto)
    {
        Ocupado = true;
        GlobosDialogo.Mostrar(transform, Vector3.zero, 2.1f, texto, colorFrase);
        var ruta = Ruta(transform.position - Vector3.up * desfase, salida);
        ruta.Add(inicio);
        yield return Caminar(ruta);
        transform.SetPositionAndRotation(inicio, giro);
        Ocupado = false;
    }

    IEnumerator IrYVolver(Vector3 destino, Vector3 mirarHacia, string texto, float segundos)
    {
        Ocupado = true;

        NavMeshHit h;
        if (NavMesh.SamplePosition(destino, out h, 1.5f, NavMesh.AllAreas)) destino = h.position;

        var ida = new List<Vector3> { salida + Vector3.up * desfase };
        ida.AddRange(Ruta(salida, destino));
        yield return Caminar(ida);

        Mirar(mirarHacia);
        if (!string.IsNullOrEmpty(texto)) GlobosDialogo.Mostrar(transform, Vector3.zero, 2.1f, texto, colorFrase);
        yield return new WaitForSeconds(segundos);

        var regreso = Ruta(transform.position - Vector3.up * desfase, salida);
        regreso.Add(inicio);
        yield return Caminar(regreso);

        transform.SetPositionAndRotation(inicio, giro);
        Ocupado = false;
    }

    List<Vector3> Ruta(Vector3 desde, Vector3 hasta)
    {
        var lista = new List<Vector3>();
        var camino = new NavMeshPath();
        if (NavMesh.SamplePosition(desde, out var a, 1f, NavMesh.AllAreas)) desde = a.position;
        if (NavMesh.CalculatePath(desde, hasta, NavMesh.AllAreas, camino) && camino.corners.Length > 0)
            foreach (var c in camino.corners) lista.Add(c + Vector3.up * desfase);
        else
            lista.Add(hasta + Vector3.up * desfase);
        return lista;
    }

    IEnumerator Caminar(List<Vector3> puntos)
    {
        foreach (var objetivo in puntos)
        {
            float limite = Time.time + 15f;
            while ((transform.position - objetivo).sqrMagnitude > 0.0025f && Time.time < limite)
            {
                float v = rep.velocidadCaminar * rep.FactorVelocidad * prisa;
                Vector3 nueva = Vector3.MoveTowards(transform.position, objetivo, v * Time.deltaTime);
                Vector3 dir = nueva - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.000001f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 12f * Time.deltaTime);
                transform.position = nueva;
                yield return null;
            }
        }
    }

    void Mirar(Vector3 punto)
    {
        Vector3 dir = punto - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir);
    }
}
