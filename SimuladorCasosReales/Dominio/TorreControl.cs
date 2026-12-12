using SimuladorCasosReales.Estructuras;

namespace SimuladorCasosReales.Dominio;

public enum TipoOperacion { Emergencia = 1, AterrizajeCombustibleBajo = 2, Aterrizaje = 3, Despegue = 4 }

/// <summary>Un avión que solicita la pista.</summary>
public class Avion
{
    public required string Vuelo { get; init; }
    public required TipoOperacion Tipo { get; init; }
    public required int MinutoSolicitud { get; init; }
    public int? MinutoAtencion { get; set; }
    public int Espera => (MinutoAtencion ?? MinutoSolicitud) - MinutoSolicitud;
    public int Prioridad => (int)Tipo;

    public static string Nombre(TipoOperacion t) => t switch
    {
        TipoOperacion.Emergencia => "Emergencia",
        TipoOperacion.AterrizajeCombustibleBajo => "Aterrizaje (combustible bajo)",
        TipoOperacion.Aterrizaje => "Aterrizaje",
        _ => "Despegue",
    };

    public override string ToString() => $"{Vuelo} · {Nombre(Tipo)} · solicitó min {MinutoSolicitud}";
}

/// <summary>
/// Simulación por minutos de una pista. Cada minuto llegan solicitudes al azar y la pista
/// atiende una operación cada <see cref="MinutosPorOperacion"/> minutos, tomando la de mayor prioridad.
/// Opcionalmente se puede usar una política FIFO para comparar.
/// </summary>
public class TorreControl
{
    private readonly ColaPrioridad<Avion> cola = new();
    private readonly Random rnd;
    private readonly bool usarPrioridad;
    private int minutoPistaLibre;
    private int consecutivo = 100;

    public TorreControl(int semilla = 2026, bool usarPrioridad = true, int minutosPorOperacion = 2)
    {
        rnd = new Random(semilla);
        this.usarPrioridad = usarPrioridad;
        MinutosPorOperacion = minutosPorOperacion;
    }

    public int MinutosPorOperacion { get; }
    public int Minuto { get; private set; }
    public List<Avion> Atendidos { get; } = new();
    public List<string> Bitacora { get; } = new();
    public Avion? EnPista { get; private set; }
    public int EnEspera => cola.Count;
    public IEnumerable<(Avion avion, int prioridad)> ColaEnOrden => cola.EnOrdenDeSalida();

    private static readonly string[] Aerolineas = { "AM", "Y4", "VB", "AA", "UA", "IB" };

    /// <summary>Registra una solicitud (la usan la simulación y los botones de la interfaz).</summary>
    public Avion Solicitar(TipoOperacion tipo)
    {
        var a = new Avion { Vuelo = $"{Aerolineas[rnd.Next(Aerolineas.Length)]}{consecutivo++}", Tipo = tipo, MinutoSolicitud = Minuto };
        cola.Enqueue(a, usarPrioridad ? a.Prioridad : 0);
        Bitacora.Add($"[min {Minuto,3}] Solicitud {a.Vuelo} ({Avion.Nombre(tipo)}) -> Enqueue(prioridad {(usarPrioridad ? a.Prioridad : 0)})");
        return a;
    }

    private TipoOperacion TipoAleatorio()
    {
        int r = rnd.Next(100);
        return r < 4 ? TipoOperacion.Emergencia : r < 14 ? TipoOperacion.AterrizajeCombustibleBajo : r < 55 ? TipoOperacion.Aterrizaje : TipoOperacion.Despegue;
    }

    /// <summary>Avanza un minuto: llegadas aleatorias (0, 1 o 2) y, si la pista está libre, atiende al siguiente.</summary>
    public void Tick(double tasaLlegadas = 0.55)
    {
        Minuto++;
        if (rnd.NextDouble() < tasaLlegadas) Solicitar(TipoAleatorio());
        if (rnd.NextDouble() < tasaLlegadas * 0.15) Solicitar(TipoAleatorio());
        if (Minuto >= minutoPistaLibre)
        {
            EnPista = null;
            if (!cola.IsEmpty())
            {
                var a = cola.Dequeue();
                a.MinutoAtencion = Minuto;
                EnPista = a;
                Atendidos.Add(a);
                minutoPistaLibre = Minuto + MinutosPorOperacion;
                Bitacora.Add($"[min {Minuto,3}] Pista asignada a {a.Vuelo} ({Avion.Nombre(a.Tipo)}), esperó {a.Espera} min -> Dequeue");
            }
        }
    }

    public record Estadistica(TipoOperacion Tipo, int Atendidos, double EsperaPromedio, int EsperaMaxima);

    public List<Estadistica> Estadisticas() => Enum.GetValues<TipoOperacion>()
        .Select(t => Atendidos.Where(a => a.Tipo == t).ToList())
        .Zip(Enum.GetValues<TipoOperacion>())
        .Select(p => new Estadistica(p.Second, p.First.Count,
            p.First.Count == 0 ? 0 : p.First.Average(a => a.Espera),
            p.First.Count == 0 ? 0 : p.First.Max(a => a.Espera)))
        .ToList();
}
