using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AgenteCAE : MonoBehaviour
{
    public bool Caminando { get; private set; }

    ReproductorEventos rep;
    string pendiente;
    Color colorPendiente;

    public static AgenteCAE Crear(ReproductorEventos r, GameObject prefab, Color color, Vector3 inicio, string nombre = "CAE")
    {
        NavMeshHit hit;
        if (NavMesh.SamplePosition(inicio, out hit, 2f, NavMesh.AllAreas)) inicio = hit.position;

        GameObject go;
        if (prefab != null)
        {
            go = Instantiate(prefab, inicio, Quaternion.identity);
            foreach (var rd in go.GetComponentsInChildren<Renderer>())
                foreach (var m in rd.materials)
                    if (m.name.StartsWith("Sueter")) m.color = color;
        }
        else
        {
            go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Destroy(go.GetComponent<Collider>());
            go.transform.position = inicio + Vector3.up;
            go.GetComponent<Renderer>().material.color = color;
        }
        go.name = nombre;

        var c = go.AddComponent<AgenteCAE>();
        c.rep = r;
        return c;
    }

    public void IrA(Vector3 destino, System.Action alLlegar = null)
    {
        StopAllCoroutines();
        StartCoroutine(Caminar(destino, alLlegar));
    }

    public void Decir(string texto, Color color)
    {
        if (Caminando)
        {
            pendiente = texto;
            colorPendiente = color;
            return;
        }
        GlobosDialogo.Mostrar(transform, Vector3.zero, 2.1f, texto, color);
    }

    public void Mirar(Vector3 punto)
    {
        Vector3 dir = punto - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir);
    }

    IEnumerator Caminar(Vector3 destino, System.Action alLlegar)
    {
        Caminando = true;

        NavMeshHit h;
        if (NavMesh.SamplePosition(destino, out h, 2f, NavMesh.AllAreas)) destino = h.position;
        float desfase = 0f;
        if (NavMesh.SamplePosition(transform.position, out h, 2f, NavMesh.AllAreas)) desfase = transform.position.y - h.position.y;

        var puntos = new List<Vector3>();
        var camino = new NavMeshPath();
        if (NavMesh.CalculatePath(transform.position - Vector3.up * desfase, destino, NavMesh.AllAreas, camino) && camino.corners.Length > 0)
            puntos.AddRange(camino.corners);
        else
            puntos.Add(destino);

        foreach (var p in puntos)
        {
            Vector3 objetivo = p + Vector3.up * desfase;
            float limite = Time.time + 20f;
            while ((transform.position - objetivo).sqrMagnitude > 0.0025f && Time.time < limite)
            {
                float v = rep.velocidadCaminar * rep.FactorVelocidad;
                Vector3 nueva = Vector3.MoveTowards(transform.position, objetivo, v * Time.deltaTime);
                Vector3 dir = nueva - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.000001f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 12f * Time.deltaTime);
                transform.position = nueva;
                yield return null;
            }
        }

        Caminando = false;
        if (pendiente != null)
        {
            GlobosDialogo.Mostrar(transform, Vector3.zero, 2.1f, pendiente, colorPendiente);
            pendiente = null;
        }
        alLlegar?.Invoke();
    }
}
