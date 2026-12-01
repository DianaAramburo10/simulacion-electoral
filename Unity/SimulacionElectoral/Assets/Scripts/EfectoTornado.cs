using UnityEngine;

// Va en el Particle System del tornado. Con el evento "Tornado" cruza la escena, oscurece y sacude la cámara.
public class EfectoTornado : MonoBehaviour
{
    public CamaraVotante camara;
    public SolReloj sol;
    public Vector3 desde = new Vector3(25f, 0f, 12f), hasta = new Vector3(-25f, 0f, -12f);
    public float segundos = 8f, temblor = 0.05f, luzConTornado = 0.5f;

    ParticleSystem remolino;
    float inicio = -1f, luzAntes;

    void Awake() => remolino = GetComponent<ParticleSystem>();
    void OnEnable() => ReproductorEventos.EventoGeneral += AlEvento;
    void OnDisable() => ReproductorEventos.EventoGeneral -= AlEvento;

    void AlEvento(EventoSim e)
    {
        if (e.tipo != "Tornado") return;
        inicio = Time.time;
        luzAntes = sol.factorClima; // puede estar lloviendo
        sol.factorClima = luzAntes * luzConTornado;
        remolino.Play();
    }

    void Update()
    {
        if (inicio < 0f) return;
        // usa segundos reales: el tornado dura lo mismo a cualquier velocidad del reloj
        float avance = (Time.time - inicio) / segundos;
        transform.position = Vector3.Lerp(desde, hasta, avance);
        camara.temblor = temblor;
        if (avance < 1f) return;
        remolino.Stop();
        camara.temblor = 0f;
        sol.factorClima = luzAntes;
        inicio = -1f;
    }
}
