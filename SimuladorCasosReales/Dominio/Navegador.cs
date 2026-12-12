using SimuladorCasosReales.Estructuras;

namespace SimuladorCasosReales.Dominio;

/// <summary>Una página visitada.</summary>
public record Pagina(string Url, DateTime Hora)
{
    public override string ToString() => $"{Url}  ({Hora:HH:mm:ss})";
}

/// <summary>
/// Historial de un navegador web con dos pilas, como en Chrome o Firefox:
///   - pilaAtras: páginas anteriores a la actual (tope = la inmediata anterior).
///   - pilaAdelante: páginas a las que se puede volver después de retroceder.
/// Visitar una página nueva vacía la pila Adelante.
/// </summary>
public class Navegador
{
    private readonly PilaEnlazada<Pagina> pilaAtras = new();
    private readonly PilaEnlazada<Pagina> pilaAdelante = new();
    private readonly List<string> bitacora = new();
    private readonly Func<DateTime> reloj;

    public Navegador(string paginaInicio = "inicio://nueva-pestaña", Func<DateTime>? reloj = null)
    {
        this.reloj = reloj ?? (() => DateTime.Now);
        Actual = new Pagina(paginaInicio, this.reloj());
    }

    public Pagina Actual { get; private set; }
    public bool PuedeAtras => !pilaAtras.IsEmpty();
    public bool PuedeAdelante => !pilaAdelante.IsEmpty();
    public IEnumerable<Pagina> Atras => pilaAtras;
    public IEnumerable<Pagina> Adelante => pilaAdelante;
    public IReadOnlyList<string> Bitacora => bitacora;

    public void Visitar(string url)
    {
        url = Normalizar(url);
        if (url == Actual.Url) return;
        pilaAtras.Push(Actual);
        Actual = new Pagina(url, reloj());
        int descartadas = pilaAdelante.Count;
        pilaAdelante.Clear();
        bitacora.Add($"Visitar {url}: Push(actual) en Atrás" + (descartadas > 0 ? $", se descartan {descartadas} de Adelante" : ""));
    }

    public bool Retroceder()
    {
        if (!PuedeAtras) { bitacora.Add("Atrás: pila vacía, no hay a dónde regresar"); return false; }
        pilaAdelante.Push(Actual);
        Actual = pilaAtras.Pop();
        bitacora.Add($"Atrás: Pop de Atrás -> {Actual.Url}; Push en Adelante");
        return true;
    }

    public bool Avanzar()
    {
        if (!PuedeAdelante) { bitacora.Add("Adelante: pila vacía"); return false; }
        pilaAtras.Push(Actual);
        Actual = pilaAdelante.Pop();
        bitacora.Add($"Adelante: Pop de Adelante -> {Actual.Url}; Push en Atrás");
        return true;
    }

    public static string Normalizar(string url)
    {
        url = url.Trim();
        if (url.Length == 0) throw new ArgumentException("La dirección está vacía.");
        if (!url.Contains("://")) url = "https://" + url;
        return url.ToLowerInvariant();
    }
}
