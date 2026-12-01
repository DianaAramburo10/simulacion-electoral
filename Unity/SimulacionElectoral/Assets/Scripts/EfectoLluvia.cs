using UnityEngine;

// Va en el Particle System de la lluvia. Se prende con el evento "Lluvia" y se apaga con "Fin lluvia".
public class EfectoLluvia : MonoBehaviour
{
    public SolReloj sol;
    public float gotasLigera = 400f, gotasModerada = 1200f, gotasFuerte = 3000f;
    public float luzConLluvia = 0.6f;

    ParticleSystem lluvia;

    void Awake() => lluvia = GetComponent<ParticleSystem>();
    void OnEnable() => ReproductorEventos.EventoGeneral += AlEvento;
    void OnDisable() => ReproductorEventos.EventoGeneral -= AlEvento;

    void AlEvento(EventoSim e)
    {
        if (e.tipo == "Lluvia")
        {
            // la intensidad viene en el texto: "Comienza lluvia ligera/moderada/fuerte."
            var emision = lluvia.emission;
            emision.rateOverTime = e.texto.Contains("fuerte") ? gotasFuerte
                                 : e.texto.Contains("ligera") ? gotasLigera : gotasModerada;
            lluvia.Play();
            sol.factorClima = luzConLluvia;
        }
        else if (e.tipo == "Fin lluvia")
        {
            lluvia.Stop();
            sol.factorClima = 1f;
        }
    }
}
