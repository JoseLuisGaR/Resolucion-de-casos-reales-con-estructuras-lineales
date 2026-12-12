using SimuladorCasosReales.Estructuras;

namespace SimuladorCasosReales.Dominio;

public static class Pruebas
{
    public static List<string> Ejecutar(out int fallas)
    {
        var r = new List<string>(); int f = 0;
        void Ver(string n, bool c) { r.Add((c ? "OK    " : "FALLA ") + n); if (!c) f++; }

        var p = new PilaEnlazada<int>();
        p.Push(1); p.Push(2); p.Push(3);
        Ver("PilaEnlazada LIFO: Pop 3,2,1", p.Pop() == 3 && p.Pop() == 2 && p.Pop() == 1 && p.IsEmpty());

        var cp = new ColaPrioridad<string>();
        cp.Enqueue("despegue", 4); cp.Enqueue("aterrizaje", 3); cp.Enqueue("emergencia", 1); cp.Enqueue("aterrizaje2", 3);
        Ver("ColaPrioridad: Peek es la emergencia", cp.Peek() == "emergencia");
        Ver("ColaPrioridad: salida emergencia, aterrizaje, aterrizaje2, despegue (desempate FIFO)",
            string.Join(",", new[] { cp.Dequeue(), cp.Dequeue(), cp.Dequeue(), cp.Dequeue() }) == "emergencia,aterrizaje,aterrizaje2,despegue");
        var grande = new ColaPrioridad<int>(); var rnd = new Random(1);
        var vals = Enumerable.Range(0, 5000).Select(_ => rnd.Next(1000)).ToArray();
        foreach (var v in vals) grande.Enqueue(v, v);
        var salida = new List<int>(); while (!grande.IsEmpty()) salida.Add(grande.Dequeue());
        Ver("ColaPrioridad con 5,000 elementos crece y sale ordenada", salida.SequenceEqual(vals.OrderBy(x => x)));
        bool lanzo = false; try { grande.Dequeue(); } catch (InvalidOperationException) { lanzo = true; }
        Ver("ColaPrioridad vacía: Dequeue lanza excepción", lanzo);

        var t0 = new DateTime(2026, 12, 11, 10, 0, 0); int s = 0;
        var nav = new Navegador("inicio://", () => t0.AddSeconds(s++));
        nav.Visitar("a.com"); nav.Visitar("b.com"); nav.Visitar("c.com");
        Ver("Navegador: actual c.com y 3 páginas en Atrás", nav.Actual.Url == "https://c.com" && nav.Atras.Count() == 3);
        nav.Retroceder(); nav.Retroceder();
        Ver("Navegador: dos veces Atrás -> a.com, Adelante tiene 2", nav.Actual.Url == "https://a.com" && nav.Adelante.Count() == 2);
        nav.Avanzar();
        Ver("Navegador: Adelante -> b.com", nav.Actual.Url == "https://b.com");
        nav.Visitar("d.com");
        Ver("Navegador: visitar nueva página vacía la pila Adelante", !nav.PuedeAdelante && nav.Actual.Url == "https://d.com");
        nav.Retroceder(); nav.Retroceder(); nav.Retroceder();
        Ver("Navegador: Atrás hasta el inicio", nav.Actual.Url == "inicio://" && !nav.PuedeAtras && !nav.Retroceder());

        var torre = new TorreControl(7);
        for (int i = 0; i < 300; i++) torre.Tick();
        var est = torre.Estadisticas().ToDictionary(e => e.Tipo);
        Ver("Torre: emergencias esperan menos que aterrizajes y despegues",
            est[TipoOperacion.Emergencia].EsperaPromedio < est[TipoOperacion.Aterrizaje].EsperaPromedio
            && est[TipoOperacion.Emergencia].EsperaPromedio < est[TipoOperacion.Despegue].EsperaPromedio);
        Ver("Torre: ninguna emergencia espera más de 2 operaciones en pista",
            torre.Atendidos.Where(a => a.Tipo == TipoOperacion.Emergencia).All(a => a.Espera <= 2 * torre.MinutosPorOperacion));
        Ver("Torre: cada avión se atiende una sola vez", torre.Atendidos.Select(a => a.Vuelo).Distinct().Count() == torre.Atendidos.Count);

        fallas = f; r.Add($"Total: {r.Count} pruebas, {f} fallas.");
        return r;
    }
}
