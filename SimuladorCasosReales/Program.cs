using System.Globalization;
using System.Text;
using SimuladorCasosReales.Dominio;
using SimuladorCasosReales.UI;

namespace SimuladorCasosReales;

internal static class Program
{
    /// <summary>
    /// Argumentos opcionales: --pruebas archivo | --comparar archivo | --captura carpeta
    /// </summary>
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Length >= 2 && args[0] == "--pruebas")
        {
            File.WriteAllLines(args[1], Pruebas.Ejecutar(out int f));
            return f == 0 ? 0 : 1;
        }
        if (args.Length >= 2 && args[0] == "--comparar")
        {
            File.WriteAllText(args[1], Comparar());
            return 0;
        }
        if (args.Length >= 2 && args[0] == "--captura")
        {
            FormPrincipal.GenerarCapturas(args[1]);
            return 0;
        }
        Application.Run(new FormPrincipal());
        return 0;
    }

    /// <summary>Promedia 20 simulaciones de 480 minutos con política de prioridad y con FIFO.</summary>
    public static string Comparar()
    {
        var ci = CultureInfo.InvariantCulture;
        var sb = new StringBuilder("politica;tipo;atendidos;espera_prom;espera_max\n");
        foreach (bool prioridad in new[] { true, false })
        {
            var acum = Enum.GetValues<TipoOperacion>().ToDictionary(t => t, _ => (n: 0, suma: 0.0, max: 0));
            for (int semilla = 1; semilla <= 20; semilla++)
            {
                var t = new TorreControl(semilla, prioridad);
                for (int m = 0; m < 480; m++) t.Tick();
                foreach (var a in t.Atendidos)
                {
                    var x = acum[a.Tipo];
                    acum[a.Tipo] = (x.n + 1, x.suma + a.Espera, Math.Max(x.max, a.Espera));
                }
            }
            foreach (var (tipo, x) in acum)
                sb.AppendLine(string.Format(ci, "{0};{1};{2};{3:F2};{4}", prioridad ? "Prioridad" : "FIFO", Avion.Nombre(tipo), x.n, x.n == 0 ? 0 : x.suma / x.n, x.max));
        }
        return sb.ToString();
    }
}
