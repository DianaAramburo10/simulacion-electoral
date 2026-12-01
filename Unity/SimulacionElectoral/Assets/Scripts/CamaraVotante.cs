using UnityEngine;
using UnityEngine.InputSystem;

// Va en la Main Camera. C = seguir al siguiente votante, V = volver a la vista general.
public class CamaraVotante : MonoBehaviour
{
    public float atras = 3.5f, arriba = 2.5f, suavidad = 5f;
    public float temblor; // lo sube EfectoTornado

    Vector3 posGeneral;
    Quaternion rotGeneral;
    Transform objetivo;
    int indice = -1;

    void Start()
    {
        posGeneral = transform.position;
        rotGeneral = transform.rotation;
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        if (k.cKey.wasPressedThisFrame) Siguiente();
        if (k.vKey.wasPressedThisFrame) objetivo = null;
    }

    void LateUpdate()
    {
        // ruido Perlin: se mueve suave, no salta cada frame
        float n = Time.time * 8f;
        var sacudida = new Vector3(Mathf.PerlinNoise(n, 0f) - 0.5f, Mathf.PerlinNoise(0f, n) - 0.5f, 0f) * 2f * temblor;
        if (objetivo == null || !objetivo.gameObject.activeInHierarchy)
        {
            transform.SetPositionAndRotation(posGeneral + sacudida, rotGeneral);
            return;
        }
        var deseada = objetivo.position - objetivo.forward * atras + Vector3.up * arriba;
        transform.position = Vector3.Lerp(transform.position, deseada, suavidad * Time.deltaTime) + sacudida;
        transform.LookAt(objetivo.position + Vector3.up * 1.2f);
    }

    void Siguiente()
{
    var votantes = VotanteSpawner.Instancia.transform;
    for (int i = 0; i < votantes.childCount; i++)
    {
        indice = (indice + 1) % votantes.childCount;
        if (votantes.GetChild(indice).gameObject.activeSelf) { objetivo = votantes.GetChild(indice); return; }
    }
}
}
