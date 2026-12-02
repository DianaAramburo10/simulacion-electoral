using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Va en un objeto vacío "Ataque". Con el evento "Ataque" llegan tantos Minions como diga "atacantes",
// caminan a las urnas y se van; si el desenlace es "Robo exitoso", se llevan las urnas.
public class EfectoAtaque : MonoBehaviour
{
    public GameObject prefabMinion;
    public Transform inicio;          // punto en la calle, por ejemplo Puntos/Cruce_Calle
    public float velocidad = 3.5f, esperaEnUrnas = 2f, tiempoMaximo = 20f;

    bool roboExitoso;

    void OnEnable() => ReproductorEventos.EventoGeneral += AlEvento;
    void OnDisable() => ReproductorEventos.EventoGeneral -= AlEvento;

    void AlEvento(EventoSim e)
    {
        if (e.tipo == "Ataque") { roboExitoso = false; StartCoroutine(Atacar(Mathf.Max(1, e.atacantes))); }
        // el desenlace llega en el mismo minuto, antes de que lleguen a las urnas
        if (e.tipo == "Robo exitoso") roboExitoso = true;
    }

    IEnumerator Atacar(int n)
    {
        var urnas = PuntosCasilla.Instancia.urnas.position;
        var minions = new List<NavMeshAgent>();
        for (int i = 0; i < n; i++)
        {
            var salida = inicio.position + new Vector3(Random.Range(-1.5f, 1.5f), 0f, Random.Range(-1.5f, 1.5f));
            if (!NavMesh.SamplePosition(salida, out var punto, 3f, NavMesh.AllAreas)) continue;
            var m = Instantiate(prefabMinion, punto.position, Quaternion.identity, transform);
            // TryGetComponent y no "??": Unity redefine el null de sus componentes
            if (!m.TryGetComponent<NavMeshAgent>(out var agente)) agente = m.AddComponent<NavMeshAgent>();
            agente.Warp(punto.position); // lo planta sobre el NavMesh
            agente.speed = velocidad;
            agente.radius = 0.3f;
            agente.isStopped = false;
            var destino = urnas + new Vector3(Random.Range(-1.5f, 1.5f), 0f, Random.Range(-0.5f, 0.5f));
            if (NavMesh.SamplePosition(destino, out var libre, 3f, NavMesh.AllAreas)) destino = libre.position;
            agente.SetDestination(destino);
            if (i == 0) StartCoroutine(Diagnostico(agente));
            minions.Add(agente);
        }

        yield return EsperarLlegada(minions);
        Animar(minions, false);
        yield return new WaitForSeconds(esperaEnUrnas);

        if (roboExitoso) LlevarseUrnas(minions);

        Animar(minions, true);
        foreach (var m in minions) m.SetDestination(inicio.position);
        yield return EsperarLlegada(minions);
        foreach (var m in minions) Destroy(m.gameObject); // si se robaron las urnas, desaparecen con ellos
    }

    IEnumerator Diagnostico(NavMeshAgent a)
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log($"[Ataque] Minion sobre NavMesh: {a.isOnNavMesh} · ruta: {a.pathStatus} · " +
                  $"distancia restante: {a.remainingDistance:F1} · velocidad: {a.velocity.magnitude:F1} · tipo de agente: {a.agentTypeID}");
    }

    IEnumerator EsperarLlegada(List<NavMeshAgent> minions)
    {
        float limite = Time.time + tiempoMaximo; // por si alguno se atora
        while (Time.time < limite && minions.Exists(m => m.pathPending || m.remainingDistance > 0.6f))
            yield return null;
    }

    void LlevarseUrnas(List<NavMeshAgent> minions)
    {
        int i = 0;
        foreach (Transform t in GameObject.Find("Mobiliario").transform)
        {
            if (!t.name.StartsWith("Urna") || minions.Count == 0) continue;
            t.SetParent(minions[i++ % minions.Count].transform, true);
            t.localPosition = new Vector3(0f, 1.1f, 0f); // la cargan sobre la cabeza
        }
    }

    static void Animar(List<NavMeshAgent> minions, bool caminando)
    {
        foreach (var m in minions)
        {
            var anim = m.GetComponentInChildren<Animator>();
            if (anim != null) anim.speed = caminando ? 1f : 0f;
        }
    }
}
