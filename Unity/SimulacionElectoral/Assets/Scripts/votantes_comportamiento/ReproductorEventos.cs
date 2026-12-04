using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class ReproductorEventos : MonoBehaviour
{
    public static ReproductorEventos Instancia { get; private set; }

    public static event System.Action<EventoSim> EventoGeneral;

    [Header("Velocidad")]
    [Tooltip("Minutos de simulación por segundo real al dar Play. Se escribe en RelojSimulacion.")]
    public float minutosPorSegundoInicial = 0.5f;
    [Tooltip("A esta velocidad del reloj los votantes caminan a velocidad normal. Si el reloj va más rápido, caminan más rápido.")]
    public float minutosPorSegundoReferencia = 0.5f;
    [Tooltip("Metros por segundo de un adulto caminando.")]
    public float velocidadCaminar = 1.3f;
    [Tooltip("Si no hay votantes en la escena, adelanta el reloj al siguiente evento.")]
    public bool saltarTiemposMuertos = true;
    [Tooltip("Si un votante queda más alto que esto (metros), se considera que está encima de algo y se baja al piso.")]
    public float alturaMaximaPiso = 0.5f;
    [Tooltip("Segundos reales mínimos que un votante se queda en cada estación (mesa, mampara, urna) antes de seguir, si va atrasado.")]
    public float permanenciaMinima = 0.6f;

    [Header("Aspecto")]
    [Tooltip("Opcional: un material URP Unlit. Si se deja vacío, se crea uno por código.")]
    public Material materialIndicador;
    public bool mostrarLeyenda = true;
    [Tooltip("Si está activo, los votantes aparecen en la calle (Cruce_Calle) y caminan a la fila.")]
    public bool aparecerEnLaCalle = false;
    [Tooltip("Color del suéter del CAE, que llega por el acta al terminar el escrutinio.")]
    public Color colorCAE = new Color(0.12f, 0.12f, 0.14f);
    [Tooltip("Color de la ropa de cada representante de partido.")]
    public Color colorPTA = new Color(0.85f, 0.47f, 0.02f);
    public Color colorMT = new Color(0.15f, 0.39f, 0.92f);
    public Color colorAJV = new Color(0.09f, 0.64f, 0.29f);
    public Color colorFN = new Color(0.58f, 0.2f, 0.92f);

    public PuntosCasilla Puntos => PuntosCasilla.Instancia;
    public float FactorVelocidad => Mathf.Clamp(reloj.minutosPorSegundo / minutosPorSegundoReferencia, 1f, 8f);

    static readonly HashSet<string> TiposDeLlegada = new HashSet<string>
        { "Formarse", "Prioridad", "Abandono", "Desiste", "Llegada tardía", "Sin casilla" };

    static readonly float[] Velocidades = { 0.25f, 0.5f, 1f, 2f, 5f };

    readonly List<AgenteVotante> fila = new List<AgenteVotante>();
    readonly List<AgenteVotante> filaMampara = new List<AgenteVotante>();
    readonly Dictionary<int, AgenteVotante> agentes = new Dictionary<int, AgenteVotante>();
    readonly AgenteVotante[] enVerificador = new AgenteVotante[3];
    readonly List<Transform> muebles = new List<Transform>();
    readonly List<EventoSim> mensajesPendientes = new List<EventoSim>();
    readonly Transform[] funcionariosEscena = new Transform[3];
    PresidenteMesa presidente;
    readonly PresidenteMesa[] mesa = new PresidenteMesa[3];
    AgenteCAE escrutadorAyudando;
    [Tooltip("Color de la ropa del escrutador que ayuda a quien se cae.")]
    public Color colorEscrutador = new Color(0.45f, 0.1f, 0.15f);
    AgenteCAE cae;
    readonly Dictionary<string, AgenteCAE> representantes = new Dictionary<string, AgenteCAE>();

    RelojSimulacion reloj;
    List<EventoSim> eventos;
    int siguiente;
    bool jsonConEventosNuevos;
    float siguienteSaltoPermitido;
    Transform puntoCalle;
    Material materialGenerado;

    void Awake() => Instancia = this;

    void Start()
    {
        reloj = RelojSimulacion.Instancia;
        eventos = VotanteSpawner.Instancia.Eventos;
        reloj.minutosPorSegundo = minutosPorSegundoInicial;

        puntoCalle = Puntos.transform.Find("Cruce_Calle");
        var mobiliario = GameObject.Find("Mobiliario");
        if (mobiliario != null)
            foreach (Transform t in mobiliario.transform) muebles.Add(t);

        jsonConEventosNuevos = eventos.Exists(e => e.tipo == "Espera mampara");
        if (GlobosDialogo.Instancia == null) gameObject.AddComponent<GlobosDialogo>();
        PrepararFuncionarios();
        VerificarEscena();
        if (!eventos.Exists(e => e.tipo == "Mensaje"))
            Debug.LogWarning("[Persona 5] El JSON no trae eventos 'Mensaje': no habrá globos de diálogo. " +
                             "Pídele a la Persona 1 el JSON con mensaje_unity.");
    }

    void PrepararFuncionarios()
    {
        string[] nombres = { "Presidente", "Primer_Secretario", "Segundo_Secretario" };
        var grupo = GameObject.Find("Funcionarios");
        for (int i = 0; i < 3; i++)
        {
            var go = GameObject.Find(nombres[i]);
            if (go != null)
            {
                funcionariosEscena[i] = go.transform;
                continue;
            }
            if (grupo == null || Puntos.funcionarios[i] == null) continue;
            float mejor = float.MaxValue;
            foreach (Transform f in grupo.transform)
            {
                float d = (f.position - Puntos.funcionarios[i].position).sqrMagnitude;
                if (d < mejor) { mejor = d; funcionariosEscena[i] = f; }
            }
        }

        if (funcionariosEscena[0] == null)
        {
            Debug.LogWarning("[Persona 5] No encontré al Presidente en la escena: no caminará en las peleas.");
            return;
        }
        for (int i = 0; i < 3; i++)
        {
            if (funcionariosEscena[i] == null) continue;
            mesa[i] = funcionariosEscena[i].GetComponent<PresidenteMesa>();
            if (mesa[i] == null) mesa[i] = funcionariosEscena[i].gameObject.AddComponent<PresidenteMesa>();
            mesa[i].Preparar(this);
        }
        presidente = mesa[0];
    }

    void VerificarEscena()
    {
        int problemas = 0;
        void Revisar(string nombre, Transform t)
        {
            if (t == null)
            {
                Debug.LogError($"[Persona 5] Falta el punto {nombre} en el objeto Puntos (PuntosCasilla).");
                problemas++;
            }
            else if (!NavMesh.SamplePosition(t.position, out var hit, 0.6f, NavMesh.AllAreas))
            {
                Debug.LogWarning($"[Persona 5] El punto {nombre} no está sobre el NavMesh. ¿Ya lo horneaste?");
                problemas++;
            }
            else if (hit.position.y - t.position.y > 0.4f)
            {
                Debug.LogWarning($"[Persona 5] El NavMesh junto a {nombre} está ENCIMA de un mueble o pared " +
                                 $"({hit.position.y:0.00} m de alto). Agrega NavMesh Modifier y vuelve a hornear.");
                problemas++;
            }
        }

        var p = Puntos;
        Revisar("Fila_Inicio", p.filaInicio);
        Revisar("Fin_De_Fila", p.filaFin);
        Revisar("Entrada_Casilla", p.entrada);
        Revisar("Espera_Mampara", p.esperaMampara);
        Revisar("Urnas", p.urnas);
        Revisar("Salida", p.salida);
        for (int i = 0; i < p.verificadores.Length; i++) Revisar($"Verificador_{i}", p.verificadores[i]);
        for (int i = 0; i < p.mamparas.Length; i++) Revisar($"Mampara {i}", p.mamparas[i]);
        Revisar("Cruce_Calle", puntoCalle);

        foreach (int lugar in new[] { 0, 3, 10, 25 })
            if (!AgenteVotante.BuscarPiso(p.LugarEnFila(lugar), 0.6f, out _))
            {
                Debug.LogWarning($"[Persona 5] El lugar {lugar} de la fila queda fuera del NavMesh.");
                problemas++;
            }

        void Camino(string desde, Transform a, string hasta, Transform b)
        {
            if (a == null || b == null) return;
            var camino = new NavMeshPath();
            bool ok = NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, camino);
            if (!ok || camino.status != NavMeshPathStatus.PathComplete)
            {
                Debug.LogError($"[Persona 5] NO hay camino de {desde} a {hasta} ({(ok ? camino.status.ToString() : "sin NavMesh")}). " +
                               "El NavMesh de adentro de la casilla no se conecta con el de afuera: revisa la puerta y los NavMesh Modifier.");
                problemas++;
            }
        }
        Camino("Fila_Inicio", p.filaInicio, "Verificador_1", p.verificadores[1]);
        Camino("Verificador_1", p.verificadores[1], "Espera_Mampara", p.esperaMampara);
        for (int i = 0; i < p.mamparas.Length; i++) Camino("Espera_Mampara", p.esperaMampara, $"Mampara {i}", p.mamparas[i]);
        Camino("Espera_Mampara", p.esperaMampara, "Urnas", p.urnas);
        Camino("Urnas", p.urnas, "Salida", p.salida);
        Camino("Salida", p.salida, "Cruce_Calle", puntoCalle);

        var alturas = new System.Text.StringBuilder("[Persona 5] Altura del NavMesh en cada punto (debe ser cerca de 0): ");
        foreach (Transform t in p.transform)
            if (NavMesh.SamplePosition(t.position, out var h, 2f, NavMesh.AllAreas))
                alturas.Append($"{t.name}={h.position.y:0.00}  ");
            else
                alturas.Append($"{t.name}=SIN NAVMESH  ");
        Debug.Log(alturas.ToString());

        if (!jsonConEventosNuevos)
            Debug.LogWarning("[Persona 5] El JSON no trae eventos 'Espera mampara' ni 'Urna'. " +
                             "Funciona, pero los tiempos son aproximados. Regenera el JSON con el modelo actualizado.");

        Debug.Log(problemas == 0
            ? $"[Persona 5] Escena lista: {eventos.Count} eventos, NavMesh y puntos correctos."
            : $"[Persona 5] Hay {problemas} problema(s) en la escena. Revisa los avisos de arriba.");
    }

    void Update()
    {
        LeerTeclado();

        while (siguiente < eventos.Count && eventos[siguiente].t_min <= reloj.t)
        {
            var e = eventos[siguiente++];
            if (e.tipo == "Mensaje") mensajesPendientes.Add(e);
            else Aplicar(e);
        }
        foreach (var m in mensajesPendientes) MostrarMensaje(m);
        mensajesPendientes.Clear();

        if (saltarTiemposMuertos) SaltarSiNoHayNadie();
    }

    void LeerTeclado()
    {
        var k = Keyboard.current;
        if (k == null) return;

        if (k.spaceKey.wasPressedThisFrame) Time.timeScale = Time.timeScale == 0f ? 1f : 0f;
        if (k.tKey.wasPressedThisFrame) saltarTiemposMuertos = !saltarTiemposMuertos;
        if (k.lKey.wasPressedThisFrame) mostrarLeyenda = !mostrarLeyenda;

        if (k.digit1Key.wasPressedThisFrame) reloj.minutosPorSegundo = Velocidades[0];
        if (k.digit2Key.wasPressedThisFrame) reloj.minutosPorSegundo = Velocidades[1];
        if (k.digit3Key.wasPressedThisFrame) reloj.minutosPorSegundo = Velocidades[2];
        if (k.digit4Key.wasPressedThisFrame) reloj.minutosPorSegundo = Velocidades[3];
        if (k.digit5Key.wasPressedThisFrame) reloj.minutosPorSegundo = Velocidades[4];
    }

    void SaltarSiNoHayNadie()
    {
        if (siguiente >= eventos.Count || Time.time < siguienteSaltoPermitido) return;
        foreach (var f in mesa) if (f != null && f.Ocupado) return;
        if (escrutadorAyudando != null) return;
        if (cae != null && cae.Caminando) return;
        foreach (var r in representantes.Values) if (r != null && r.Caminando) return;
        foreach (var a in agentes.Values)
            if (a.gameObject.activeSelf) return;

        float proximo = eventos[siguiente].t_min;
        if (proximo - reloj.t > 2f)
        {
            reloj.t = proximo - 0.5f;
            siguienteSaltoPermitido = Time.time + 2f;
        }
    }

    void Aplicar(EventoSim e)
    {
        if (e.tipo == "Mensaje") return;
        if (e.votante == 0)
        {
            AplicarGeneral(e);
            return;
        }

        var a = Agente(e);
        if (a == null) return;

        var p = Puntos;
        if (e.tipo != "Espera mampara" && filaMampara.Remove(a)) ReacomodarFilaMampara();
        switch (e.tipo)
        {
            case "Formarse":
                EntrarAFila(a, false);
                break;

            case "Prioridad":
                EntrarAFila(a, true);
                break;

            case "Verificación":
            {
                int r = Mathf.Clamp(e.recurso, 0, p.verificadores.Length - 1);
                SalirDeFila(a);

                var anterior = enVerificador[r];
                if (!jsonConEventosNuevos && anterior != null && anterior != a &&
                    anterior.gameObject.activeSelf && anterior.Estado == EstadoVotante.Verificando)
                    anterior.IrA(PuntoEsperaMampara(anterior), EstadoVotante.EsperandoMampara);
                enVerificador[r] = a;
                Vector3 destino = p.verificadores[r].position;
                Vector3? mirar = Posicion(p.funcionarios[r]);
                a.Encolar(() => a.IrA(destino, EstadoVotante.Verificando, mirar));
                break;
            }

            case "Espera mampara":
                filaMampara.Add(a);
                a.Encolar(() => a.IrA(LugarMampara(a), EstadoVotante.EsperandoMampara, MiraMampara()));
                break;

            case "Mampara":
            {
                int r = Mathf.Clamp(e.recurso, 0, p.mamparas.Length - 1);
                Vector3 destino = p.mamparas[r].position;
                Vector3? mirar = MuebleMasCercano(destino, "Mampara");
                a.Encolar(() => a.IrA(destino, EstadoVotante.EnMampara, mirar));
                break;
            }

            case "Urna":
            {
                Vector3 destino = PuntoUrna(a);
                Vector3? mirar = MuebleMasCercano(destino, "Urna");
                a.Encolar(() => a.IrA(destino, EstadoVotante.EnUrna, mirar));
                break;
            }

            case "Salida":
            {
                SalirDeFila(a);
                Vector3 salida = p.salida.position, calle = PuntoCalle(a), urna = PuntoUrna(a);
                if (jsonConEventosNuevos)
                    a.Encolar(() => a.Irse(EstadoVotante.Voto, false, false, salida, calle));
                else
                    a.Encolar(() => a.Irse(EstadoVotante.Voto, false, false, urna, salida, calle));
                break;
            }

            case "Credencial":
            case "Doble voto":
            {
                SalirDeFila(a);
                Vector3 salida = p.salida.position, calle = PuntoCalle(a);
                a.Encolar(() => a.Irse(EstadoVotante.Rechazado, true, false, salida, calle));
                break;
            }

            case "Seguridad":
                SalirDeFila(a);
                a.Interrumpir();
                a.Irse(EstadoVotante.Retirado, true, false, PuntoCalle(a));
                break;

            case "Huida":
                SalirDeFila(a);
                a.Interrumpir();
                a.Irse(EstadoVotante.Abandono, true, true, PuntoCalle(a));
                break;

            case "Evacuación":
                SalirDeFila(a);
                a.Interrumpir();
                if (e.estado != null && e.estado.Contains("regresará"))
                    a.IrA(PuntoEvacuacion(a), EstadoVotante.Evacuado);
                else
                    a.Irse(EstadoVotante.Evacuado, true, true, PuntoEvacuacion(a), PuntoCalle(a));
                break;

            case "Tropiezo":
                if (e.texto != null && e.texto.Contains("se cae"))
                {
                    a.Caer();
                    EscrutadorAyuda(a);
                }
                else a.Tropezar();
                break;

            case "Toma de fila":

                SalirDeFila(a);
                a.Interrumpir();
                int asiento = IndiceMesa(e.texto);
                if (asiento < 0) asiento = 1;
                if (p.funcionarios[asiento] != null)
                    a.IrA(p.funcionarios[asiento].position, EstadoVotante.Funcionario,
                          Posicion(p.verificadores[asiento]));
                break;

            default:
                SalirDeFila(a);
                a.Interrumpir();
                a.Irse(EstadoVotante.Abandono, true, false, PuntoCalle(a));
                break;
        }
    }

    void AplicarGeneral(EventoSim e)
    {
        if (e.tipo == "Pelea")
        {
            var m = Regex.Match(e.texto ?? "", @"Votantes (\d+) y (\d+)");
            if (m.Success)
            {
                Vector3 suma = Vector3.zero;
                int n = 0;
                for (int g = 1; g <= 2; g++)
                    if (agentes.TryGetValue(int.Parse(m.Groups[g].Value), out var a) && a.gameObject.activeSelf)
                    {
                        a.Pelear();
                        suma += a.transform.position;
                        n++;
                    }
                if (n > 0 && presidente != null) presidente.Intervenir(suma / n);
            }
        }
        else if (e.tipo == "Funcionario ausente") FuncionarioAusente(e.texto);
        else if (e.tipo == "Ataque") FuncionariosProtegen();
        else if (e.tipo == "Robo exitoso" && presidente != null)
            GlobosDialogo.Mostrar(presidente.transform, Vector3.zero, 2.1f, "¡Se llevan las urnas!", new Color(0.85f, 0.2f, 0.2f));
        else if (e.tipo == "Escrutinio") LleganRepresentantes();
        else if (e.tipo == "Fin escrutinio") LlegaCAE();
        else if (e.tipo == "Acta firmada") SeVanRepresentantes();
        else if (e.tipo == "PREP")
        {
            SeVanRepresentantes();
            CAESeVa();
        }
        EventoGeneral?.Invoke(e);
    }

    static int IndiceMesa(string texto)
    {
        if (string.IsNullOrEmpty(texto)) return -1;
        int como = texto.IndexOf(" como ");
        if (como >= 0) texto = texto.Substring(como);
        if (texto.Contains("Presidente")) return 0;
        if (texto.Contains("Primer secretario")) return 1;
        if (texto.Contains("Segundo secretario")) return 2;
        return -1;
    }

    void FuncionarioAusente(string texto)
    {
        int i = IndiceMesa(texto);
        if (i < 0 || mesa[i] == null) return;
        mesa[i].Ausentar();
        if (texto.Contains("suplente") && !texto.Contains("no hay suplente"))
            mesa[i].LlegarComoSuplente(PuntoCalle(), "Llego como suplente");
    }

    void FuncionariosProtegen()
    {
        if (Puntos.urnas == null) return;
        Vector3 calle = PuntoCalle();
        for (int i = 0; i < 3; i++)
        {
            if (mesa[i] == null) continue;
            Vector3 lugar = Puntos.urnas.position + Vector3.right * (i - 1) * 0.9f + Vector3.forward * 0.8f;
            mesa[i].Proteger(lugar, calle, i == 0 ? "¡Protejan la urna!" : "");
        }
    }

    void EscrutadorAyuda(AgenteVotante a)
    {
        if (escrutadorAyudando != null || Puntos.funcionarios[2] == null) return;
        Vector3 inicio = Puntos.funcionarios[2].position + Vector3.left * 1.5f + Vector3.forward * 1.2f;
        var esc = AgenteCAE.Crear(this, VotanteSpawner.Instancia.prefabHombre, colorEscrutador, inicio, "Escrutador");
        escrutadorAyudando = esc;
        Vector3 junto = a.transform.position + Vector3.right * 0.7f;
        esc.IrA(junto, () =>
        {
            esc.Mirar(a.transform.position);
            esc.Decir("¿Está bien? Le ayudo", ColorMensaje("agree"));
            StartCoroutine(Despues(2.5f, () => esc.IrA(inicio, () =>
            {
                Destroy(esc.gameObject);
                escrutadorAyudando = null;
            })));
        });
    }

    void LleganRepresentantes()
    {
        if (representantes.Count > 0 || Puntos.verificadores == null || Puntos.verificadores.Length < 2) return;
        string[] partidos = { "PTA", "MT", "AJV", "FN" };
        Color[] colores = { colorPTA, colorMT, colorAJV, colorFN };
        Vector3 centro = Puntos.verificadores[1].position + Vector3.forward * 0.9f;
        Vector3 mirar = Puntos.funcionarios[1] != null ? Puntos.funcionarios[1].position : centro + Vector3.back;
        var sp = VotanteSpawner.Instancia;
        for (int i = 0; i < partidos.Length; i++)
        {
            var prefab = i % 2 == 0 ? sp.prefabHombre : sp.prefabMujer;
            Vector3 inicio = PuntoCalle() + Vector3.right * (i - 1.5f) * 0.9f;
            var r = AgenteCAE.Crear(this, prefab, colores[i], inicio, "Representante_" + partidos[i]);
            Vector3 lugar = centro + Vector3.right * (i - 1.5f) * 0.8f;
            r.IrA(lugar, () => r.Mirar(mirar));
            representantes["Representante " + partidos[i]] = r;
        }
    }

    void SeVanRepresentantes()
    {
        int i = 0;
        foreach (var r in representantes.Values)
        {
            if (r == null) continue;
            var c = r;
            Vector3 destino = PuntoCalle() + Vector3.right * (i++ - 1.5f) * 0.9f;
            c.IrA(destino, () => Destroy(c.gameObject));
        }
        representantes.Clear();
    }

    void LlegaCAE()
    {
        if (cae != null || Puntos.salida == null) return;
        cae = AgenteCAE.Crear(this, VotanteSpawner.Instancia.prefabHombre, colorCAE, PuntoCalle());
        Vector3 mirar = funcionariosEscena[0] != null ? funcionariosEscena[0].position : Puntos.urnas.position;
        var c = cae;
        c.IrA(Puntos.salida.position, () => c.Mirar(mirar));
    }

    void CAESeVa()
    {
        if (cae == null) return;
        var c = cae;
        cae = null;
        c.Decir("CAE: Acta enviada al PREP", ColorMensaje("agree"));
        StartCoroutine(Despues(2f, () => c.IrA(PuntoCalle(), () => Destroy(c.gameObject))));
    }

    System.Collections.IEnumerator Despues(float segundos, System.Action accion)
    {
        yield return new WaitForSeconds(segundos);
        accion();
    }

    void MostrarMensaje(EventoSim e)
    {
        string emisor = e.emisor ?? "";
        Transform objetivo = null;
        Vector3 posicion = Vector3.zero;
        string texto = Frase(e.performativa, e.contenido);

        if (emisor.StartsWith("Votante"))
        {
            if (!agentes.TryGetValue(e.votante, out var a) || !a.gameObject.activeSelf) return;
            objetivo = a.transform;
        }
        else if (emisor == "Presidente") objetivo = funcionariosEscena[0];
        else if (emisor == "Primer secretario") objetivo = funcionariosEscena[1];
        else if (emisor == "Segundo secretario") objetivo = funcionariosEscena[2];
        else if (emisor.StartsWith("Representante"))
        {
            texto = $"{emisor}: {texto}";
            if (representantes.TryGetValue(emisor, out var r) && r != null)
            {
                r.Decir(texto, ColorMensaje(e.performativa));
                return;
            }
            if (Puntos.funcionarios[1] != null) posicion = Puntos.funcionarios[1].position + Vector3.forward * 0.9f;
        }
        else if (emisor == "CAE")
        {
            texto = $"CAE: {texto}";
            if (cae != null)
            {
                cae.Decir(texto, ColorMensaje(e.performativa));
                return;
            }
            if (Puntos.salida != null) posicion = Puntos.salida.position;
        }

        if (objetivo == null && posicion == Vector3.zero) return;
        GlobosDialogo.Mostrar(objetivo, posicion, 2.1f, texto, ColorMensaje(e.performativa));
    }

    static string Frase(string performativa, string contenido)
    {
        if (performativa == "inform" &&
            (contenido == "vigente" || contenido == "ya votó" || contenido == "vencida" ||
             contenido == "no_aparece" || contenido == "casilla_equivocada"))
            return "Aquí está mi credencial";
        switch (contenido)
        {
            case "muestre su credencial": return "Muestre su credencial, por favor";
            case "pase a la mampara": return "Todo bien, pase a la mampara";
            case "pido pasar primero": return "¿Puedo pasar primero?";
            case "pase primero": return "Sí, pase primero";
            case "pido recuento": return "Pido que se recuente ese voto";
            case "se recuenta el voto": return "De acuerdo, se recuenta";
            case "acta lista": return "El acta está lista";
            case "llevo el acta al PREP": return "Llevo el acta al PREP";
            case "muévanse bajo techo": return "Muévanse bajo el techo";
            case "me muevo": return "Sí, ya me muevo";
            case "retírese de la fila": return "Retírese de la fila, por favor";
            case "me retiro": return "Está bien, me voy";
            case "ya_voto": return "Usted ya votó, no puede votar otra vez";
            case "vencida": return "Su credencial está vencida";
            case "no_aparece": return "No aparece en la lista nominal";
            case "casilla_equivocada": return "Le toca otra casilla";
        }
        if (string.IsNullOrEmpty(contenido)) return "";
        return char.ToUpper(contenido[0]) + contenido.Substring(1);
    }

    static Color ColorMensaje(string performativa)
    {
        switch (performativa)
        {
            case "request": return new Color(0.2f, 0.45f, 0.9f);
            case "agree": return new Color(0.15f, 0.6f, 0.3f);
            case "refuse": return new Color(0.85f, 0.2f, 0.2f);
            default: return new Color(0.35f, 0.35f, 0.4f);
        }
    }

    AgenteVotante Agente(EventoSim e)
    {
        if (!agentes.TryGetValue(e.votante, out var a))
        {
            var votante = VotanteSpawner.Instancia.Obtener(e.votante);
            a = votante.gameObject.AddComponent<AgenteVotante>();
            a.Preparar(this, e);
            agentes[e.votante] = a;
            a.Aparecer(PuntoAparicion());
        }
        else if (!a.gameObject.activeSelf)
        {
            if (!TiposDeLlegada.Contains(e.tipo)) return null;
            a.gameObject.SetActive(true);
            a.Aparecer(PuntoAparicion());
        }
        return a;
    }

    void EntrarAFila(AgenteVotante a, bool conPrioridad)
    {
        if (fila.Contains(a)) return;
        int posicion = fila.Count;
        if (conPrioridad)
        {
            posicion = 0;
            for (int i = 0; i < fila.Count; i++)
                if (fila[i].Prioritario) posicion = i + 1;
        }
        fila.Insert(posicion, a);
        ReacomodarFila();
    }

    void SalirDeFila(AgenteVotante a)
    {
        if (fila.Remove(a)) ReacomodarFila();
    }

    void ReacomodarFila()
    {
        Vector3 haciaLaEntrada = (Puntos.filaInicio.position - Puntos.filaFin.position).normalized;
        for (int i = 0; i < fila.Count; i++)
        {
            Vector3 lugar = Puntos.LugarEnFila(i);
            if (fila[i].Lugar != i || fila[i].Estado != EstadoVotante.EnFila)
                fila[i].ActualizarLugar(i, lugar, lugar + haciaLaEntrada);
        }
    }

    public AgenteVotante Adelante(AgenteVotante a)
    {
        int i = fila.IndexOf(a);
        return i > 0 ? fila[i - 1] : null;
    }

    Vector3 PuntoAparicion()
    {
        if (aparecerEnLaCalle && puntoCalle != null) return puntoCalle.position;
        return Puntos.LugarEnFila(fila.Count + 3);
    }

    static Vector3? Posicion(Transform t) => t != null ? t.position : (Vector3?)null;

    Vector3 PuntoCalle() => puntoCalle != null ? puntoCalle.position : Puntos.salida.position + Vector3.forward * 6f;

    Vector3 PuntoCalle(AgenteVotante a)
    {
        int id = a.GetComponent<Votante>().id;
        float angulo = id * 137.5f * Mathf.Deg2Rad;
        return PuntoCalle() + new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo)) * (1f + id % 3);
    }

    Vector3 LugarMampara(AgenteVotante a) =>
        Puntos.esperaMampara.position + Vector3.right * 0.7f * Mathf.Max(0, filaMampara.IndexOf(a));

    Vector3 MiraMampara() => Puntos.esperaMampara.position + Vector3.left * 2f;

    void ReacomodarFilaMampara()
    {
        foreach (var v in filaMampara)
            if (v.Estado == EstadoVotante.EsperandoMampara)
                v.IrA(LugarMampara(v), EstadoVotante.EsperandoMampara, MiraMampara());
    }

    Vector3 PuntoEsperaMampara(AgenteVotante a)
    {
        int id = a.GetComponent<Votante>().id;
        float angulo = id * 137.5f * Mathf.Deg2Rad;
        float radio = 0.35f + (id % 3) * 0.2f;
        return Puntos.esperaMampara.position + new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo)) * radio;
    }

    Vector3 PuntoUrna(AgenteVotante a)
    {
        int id = a.GetComponent<Votante>().id;
        return Puntos.urnas.position + Puntos.urnas.right * (((id % 5) - 2) * 0.55f);
    }

    Vector3 PuntoEvacuacion(AgenteVotante a)
    {
        int id = a.GetComponent<Votante>().id;
        float angulo = id * 137.5f * Mathf.Deg2Rad;
        return PuntoCalle() + new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo)) * 2.5f;
    }

    Vector3? MuebleMasCercano(Vector3 desde, string prefijo)
    {
        Transform mejor = null;
        float mejorDist = float.MaxValue;
        foreach (var t in muebles)
        {
            if (!t.name.StartsWith(prefijo)) continue;
            float d = (t.position - desde).sqrMagnitude;
            if (d < mejorDist) { mejorDist = d; mejor = t; }
        }
        return mejor != null ? mejor.position : (Vector3?)null;
    }

    public Material MaterialBaseIndicador()
    {
        if (materialIndicador != null) return materialIndicador;
        if (materialGenerado == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            materialGenerado = new Material(shader);
        }
        return materialGenerado;
    }

    void OnGUI()
    {
        if (!mostrarLeyenda || reloj == null) return;

        var estados = (EstadoVotante[])System.Enum.GetValues(typeof(EstadoVotante));
        float alto = 24f * estados.Length + 95f;
        GUILayout.BeginArea(new Rect(Screen.width - 250f, 10f, 240f, alto), GUI.skin.box);
        GUILayout.Label($"Reloj x{reloj.minutosPorSegundo:0.##} min/s {(Time.timeScale == 0f ? "· PAUSA" : "")}");
        GUILayout.Label($"En fila (Unity): {fila.Count} · Saltos: {(saltarTiemposMuertos ? "sí" : "no")}");
        GUILayout.Label("Espacio pausa · 1-5 velocidad · T saltos · L ocultar");
        foreach (var estado in estados)
        {
            GUILayout.BeginHorizontal();
            Rect cuadro = GUILayoutUtility.GetRect(14f, 14f, GUILayout.Width(14f), GUILayout.Height(14f));
            Color antes = GUI.color;
            GUI.color = ColoresEstado.De(estado);
            GUI.DrawTexture(cuadro, Texture2D.whiteTexture);
            GUI.color = antes;
            GUILayout.Label(ColoresEstado.Nombre(estado));
            GUILayout.EndHorizontal();
        }
        GUILayout.EndArea();
    }
}
