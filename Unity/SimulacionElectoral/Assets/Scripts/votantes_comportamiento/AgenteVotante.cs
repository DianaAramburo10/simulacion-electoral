using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AgenteVotante : MonoBehaviour
{
    public EstadoVotante Estado { get; private set; } = EstadoVotante.Llegando;
    public bool Prioritario { get; private set; }
    public int Lugar { get; private set; } = -1;

    ReproductorEventos rep;
    NavMeshAgent nav;
    Votante votante;
    Material materialIndicador;

    readonly Queue<Vector3> ruta = new Queue<Vector3>();
    Vector3 mirarHacia;
    bool tieneMirar, ocultarAlLlegar, corriendo;
    float multiplicadorVelocidad = 1f;
    float quietoHasta;
    Vector3 destinoActual;
    float atoradoDesde = -1f;
    float siguienteRevisionAltura;

    readonly Queue<System.Action> pendientes = new Queue<System.Action>();
    bool llegoAlDestino;
    float llegoEn;
    public int Pendientes => pendientes.Count;
    float ordenEn;

    public void Preparar(ReproductorEventos r, EventoSim datos)
    {
        rep = r;
        votante = GetComponent<Votante>();
        Prioritario = datos.prioritario;

        bool silla = datos.motivo_prioridad == "discapacidad";
        if (datos.edad >= 65) multiplicadorVelocidad = 0.8f;
        if (silla) multiplicadorVelocidad = 0.85f;

        float alto = AlturaModelo();

        nav = GetComponent<NavMeshAgent>();
        if (nav == null) nav = gameObject.AddComponent<NavMeshAgent>();
        nav.baseOffset = 0f;
        nav.radius = silla ? 0.4f : 0.25f;
        nav.height = Mathf.Max(1.2f, alto);
        nav.acceleration = 20f;
        nav.angularSpeed = 720f;
        nav.stoppingDistance = 0.05f;
        nav.autoBraking = true;
        nav.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;

        CrearIndicador(alto);
        CambiarEstado(EstadoVotante.Llegando);
    }

    float AlturaModelo()
    {
        var renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return 1.7f;
        Bounds b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);
        return b.max.y - transform.position.y;
    }

    void CrearIndicador(float alto)
    {
        var esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        esfera.name = "Indicador_Estado";
        Destroy(esfera.GetComponent<Collider>());
        esfera.transform.SetParent(transform, false);
        esfera.transform.localPosition = new Vector3(0f, alto + 0.3f, 0f);
        esfera.transform.localScale = Vector3.one * 0.22f;

        var render = esfera.GetComponent<Renderer>();
        render.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        render.receiveShadows = false;
        materialIndicador = new Material(rep.MaterialBaseIndicador());
        render.sharedMaterial = materialIndicador;
    }

    void OnEnable()
    {
        quietoHasta = 0f;
        if (nav != null) nav.updateRotation = true;
    }

    public void Aparecer(Vector3 posicion)
    {
        if (BuscarPiso(posicion, 2f, out var enPiso)) nav.Warp(enPiso);
        else
        {
            nav.Warp(posicion);
            Debug.LogWarning($"[Persona 5] {name}: no hay NavMesh en el piso cerca de {posicion}. " +
                             "Revisa el horneado del NavMesh (NavMesh Modifier en muebles y paredes).");
        }
        ruta.Clear();
        ocultarAlLlegar = corriendo = tieneMirar = false;
        Lugar = -1;
        CambiarEstado(EstadoVotante.Llegando);
    }

    public void IrA(Vector3 destino, EstadoVotante estado, Vector3? mirar = null)
    {
        ruta.Clear();
        ruta.Enqueue(destino);
        ocultarAlLlegar = corriendo = false;
        tieneMirar = mirar.HasValue;
        if (tieneMirar) mirarHacia = mirar.Value;
        Lugar = -1;
        CambiarEstado(estado);
        SiguientePunto();
    }

    public void ActualizarLugar(int lugar, Vector3 posicion, Vector3 mirar)
    {
        Lugar = lugar;
        ruta.Clear();
        ruta.Enqueue(posicion);
        ocultarAlLlegar = corriendo = false;
        tieneMirar = true;
        mirarHacia = mirar;
        CambiarEstado(EstadoVotante.EnFila);
        SiguientePunto();
    }

    public void Irse(EstadoVotante estado, bool sinVotar, bool correr, params Vector3[] puntos)
    {
        ruta.Clear();
        foreach (var p in puntos) ruta.Enqueue(p);
        ocultarAlLlegar = true;
        corriendo = correr;
        tieneMirar = false;
        Lugar = -1;
        CambiarEstado(estado);

        if (sinVotar && votante != null) votante.ColorSueter(Color.red);
        SiguientePunto();
    }

    public void Encolar(System.Action paso)
    {
        bool libre = Estado == EstadoVotante.EnFila || Estado == EstadoVotante.Llegando ||
                     (llegoAlDestino && Time.time - llegoEn >= rep.permanenciaMinima);
        if (libre && pendientes.Count == 0) paso();
        else pendientes.Enqueue(paso);
    }

    public void Interrumpir() => pendientes.Clear();

    public void Tropezar()
    {
        if (isActiveAndEnabled) StartCoroutine(Inclinarse(25f, 0.8f));
    }

    public void Caer()
    {
        if (isActiveAndEnabled) StartCoroutine(Inclinarse(80f, 2.5f));
    }

    public void Pelear()
    {
        if (isActiveAndEnabled) StartCoroutine(Sacudirse());
    }

    void SiguientePunto()
    {
        if (nav == null || !nav.isOnNavMesh || ruta.Count == 0) return;
        var p = ruta.Dequeue();
        if (BuscarPiso(p, 2f, out var enPiso)) p = enPiso;
        destinoActual = p;
        ordenEn = Time.time;
        llegoAlDestino = false;
        nav.isStopped = false;
        nav.SetDestination(p);
    }

    public static bool BuscarPiso(Vector3 punto, float radio, out Vector3 enPiso)
    {
        enPiso = punto;
        if (!NavMesh.SamplePosition(punto, out var hit, radio, NavMesh.AllAreas)) return false;
        if (hit.position.y - punto.y > 0.4f) return false;
        enPiso = hit.position;
        return true;
    }

    bool Llego()
    {
        if (nav.pathPending || Time.time - ordenEn < 0.2f) return false;
        Vector3 d = destinoActual - transform.position;
        d.y = 0f;
        if (d.magnitude <= 0.35f) return true;
        return !nav.hasPath && nav.velocity.sqrMagnitude < 0.01f;
    }

    void Update()
    {
        if (nav == null || !nav.isOnNavMesh) return;

        float prisa = 1f + 0.5f * Mathf.Min(pendientes.Count, 3);
        nav.speed = rep.velocidadCaminar * rep.FactorVelocidad * multiplicadorVelocidad * prisa * (corriendo ? 1.8f : 1f);

        if (Time.time >= siguienteRevisionAltura)
        {
            siguienteRevisionAltura = Time.time + 3f;
            if (transform.position.y - nav.baseOffset > rep.alturaMaximaPiso) BajarAlPiso();
        }

        if (Time.time < quietoHasta)
        {
            nav.isStopped = true;
            return;
        }

        nav.isStopped = Estado == EstadoVotante.EnFila && DebeEsperarTurno();

        if (ocultarAlLlegar && ruta.Count == 0 && (CercaDelDestino(1.5f) || Atorado()))
        {
            Ocultar();
            return;
        }

        if (!Llego()) return;

        if (ruta.Count > 0) { SiguientePunto(); return; }
        if (ocultarAlLlegar) { Ocultar(); return; }

        if (!llegoAlDestino) { llegoAlDestino = true; llegoEn = Time.time; }
        if (tieneMirar) Girar();

        if (pendientes.Count > 0 && Time.time - llegoEn >= rep.permanenciaMinima)
            pendientes.Dequeue()();
    }

    void Ocultar()
    {
        pendientes.Clear();
        gameObject.SetActive(false);
    }

    bool CercaDelDestino(float metros)
    {
        Vector3 d = destinoActual - transform.position;
        d.y = 0f;
        return d.magnitude <= metros;
    }

    bool Atorado()
    {
        if (nav.pathPending || Time.time - ordenEn < 1f || nav.velocity.sqrMagnitude > 0.01f)
        {
            atoradoDesde = -1f;
            return false;
        }
        if (atoradoDesde < 0f) atoradoDesde = Time.time;
        return Time.time - atoradoDesde > 1.5f;
    }

    static bool avisoAltura;

    void BajarAlPiso()
    {
        Vector3 abajo = transform.position;
        abajo.y = 0f;
        if (!BuscarPiso(abajo, 4f, out var enPiso)) return;
        if (!avisoAltura)
        {
            avisoAltura = true;
            Debug.LogWarning($"[Persona 5] {name} estaba a {transform.position.y:0.00} m de alto " +
                             $"(baseOffset {nav.baseOffset:0.00}). Lo bajé al piso.");
        }
        nav.Warp(enPiso);

        if (destinoActual != Vector3.zero)
        {
            nav.isStopped = false;
            nav.SetDestination(destinoActual);
        }
    }

    bool DebeEsperarTurno()
    {
        var adelante = rep.Adelante(this);
        if (adelante == null || !adelante.isActiveAndEnabled) return false;

        Vector3 haciaAdelante = adelante.transform.position - transform.position;
        haciaAdelante.y = 0f;
        if (haciaAdelante.magnitude > rep.Puntos.separacionFila * 0.9f) return false;

        Vector3 haciaDestino = nav.destination - transform.position;
        haciaDestino.y = 0f;
        if (haciaDestino.magnitude < 0.1f) return false;

        return Vector3.Dot(haciaDestino.normalized, haciaAdelante.normalized) > 0.3f;
    }

    void Girar()
    {
        Vector3 dir = mirarHacia - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), 360f * Time.deltaTime);
    }

    void CambiarEstado(EstadoVotante nuevo)
    {
        Estado = nuevo;
        if (materialIndicador != null) materialIndicador.color = ColoresEstado.De(nuevo);
    }

    IEnumerator Inclinarse(float angulo, float espera)
    {
        quietoHasta = Time.time + espera + 0.8f;
        nav.updateRotation = false;
        Quaternion inicial = transform.rotation;
        Quaternion caido = inicial * Quaternion.Euler(angulo, 0f, 0f);
        for (float k = 0f; k < 1f; k += Time.deltaTime * 5f)
        {
            transform.rotation = Quaternion.Slerp(inicial, caido, k);
            yield return null;
        }
        yield return new WaitForSeconds(espera);
        for (float k = 0f; k < 1f; k += Time.deltaTime * 3f)
        {
            transform.rotation = Quaternion.Slerp(caido, inicial, k);
            yield return null;
        }
        transform.rotation = inicial;
        nav.updateRotation = true;
    }

    IEnumerator Sacudirse()
    {
        const float duracion = 2f;
        quietoHasta = Time.time + duracion;
        nav.updateRotation = false;
        Quaternion inicial = transform.rotation;
        float fin = Time.time + duracion;
        while (Time.time < fin)
        {
            float k = Mathf.Sin(Time.time * 30f);
            transform.rotation = inicial * Quaternion.Euler(0f, k * 15f, 0f);
            materialIndicador.color = k > 0f ? new Color(1f, 0.4f, 0f) : ColoresEstado.De(Estado);
            yield return null;
        }
        transform.rotation = inicial;
        materialIndicador.color = ColoresEstado.De(Estado);
        nav.updateRotation = true;
    }
}
