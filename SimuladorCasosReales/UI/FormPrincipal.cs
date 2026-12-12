using SimuladorCasosReales.Dominio;

namespace SimuladorCasosReales.UI;

/// <summary>Ventana principal con los dos casos reales y las pruebas.</summary>
public class FormPrincipal : Form
{
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };

    // ---- Navegador
    private Navegador nav = new();
    private readonly TextBox txtUrl = new() { Width = 430 };
    private readonly Button btnAtras = new() { Text = "◀", Width = 44, Height = 30 };
    private readonly Button btnAdelante = new() { Text = "▶", Width = 44, Height = 30 };
    private readonly Button btnIr = new() { Text = "Ir", Width = 60, Height = 30 };
    private readonly Label lblPagina = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = Color.FromArgb(31, 58, 95), BackColor = Color.FromArgb(240, 245, 252) };
    private readonly ListBox lstAtras = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly ListBox lstAdelante = new() { Dock = DockStyle.Fill, IntegralHeight = false };
    private readonly ListBox lstBitNav = new() { Dock = DockStyle.Fill, IntegralHeight = false, Font = new Font("Consolas", 9f) };

    // ---- Torre de control
    private TorreControl torre = new();
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 400 };
    private readonly Button btnIniciar = new() { Text = "Iniciar", Width = 90, Height = 30 };
    private readonly Button btnPaso = new() { Text = "+1 minuto", Width = 90, Height = 30 };
    private readonly Button btnEmergencia = new() { Text = "Declarar emergencia", Width = 160, Height = 30, BackColor = Color.FromArgb(255, 205, 210) };
    private readonly Button btnReiniciar = new() { Text = "Reiniciar", Width = 90, Height = 30 };
    private readonly CheckBox chkPrioridad = new() { Text = "Usar cola de prioridad (si no: FIFO)", Checked = true, AutoSize = true, Margin = new Padding(10, 8, 3, 3) };
    private readonly Label lblPista = new() { AutoSize = true, Margin = new Padding(10, 8, 3, 3), Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
    private readonly ListView lvCola = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true };
    private readonly DataGridView gridEst = new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White };
    private readonly ListBox lstBitTorre = new() { Dock = DockStyle.Fill, IntegralHeight = false, Font = new Font("Consolas", 9f) };

    private readonly ListBox lstPruebas = new() { Dock = DockStyle.Fill, Font = new Font("Consolas", 10f) };

    public FormPrincipal()
    {
        Text = "Tarea 3.3 - Casos reales: historial de navegación (pilas) y torre de control (cola de prioridad)";
        ClientSize = new Size(1060, 660);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10f);
        Controls.Add(tabs);
        tabs.TabPages.Add(PestanaNavegador());
        tabs.TabPages.Add(PestanaTorre());
        tabs.TabPages.Add(PestanaPruebas());
        RefrescarNavegador();
        RefrescarTorre();
    }

    private static GroupBox Grupo(string t, Control c) { var g = new GroupBox { Text = t, Dock = DockStyle.Fill, Padding = new Padding(6) }; g.Controls.Add(c); return g; }

    // ===================================================== Navegador
    private TabPage PestanaNavegador()
    {
        var p = new TabPage("Historial de navegación (2 pilas)");
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 84, Padding = new Padding(6) };
        barra.Controls.AddRange(new Control[] { btnAtras, btnAdelante, txtUrl, btnIr });
        barra.SetFlowBreak(btnIr, true);
        foreach (var sitio in new[] { "tecnm.mx", "github.com", "learn.microsoft.com", "wikipedia.org", "youtube.com" })
        {
            var l = new LinkLabel { Text = sitio, AutoSize = true, Margin = new Padding(8, 6, 8, 0) };
            l.LinkClicked += (_, _) => Visitar(sitio);
            barra.Controls.Add(l);
        }
        btnAtras.Click += (_, _) => { nav.Retroceder(); RefrescarNavegador(); };
        btnAdelante.Click += (_, _) => { nav.Avanzar(); RefrescarNavegador(); };
        btnIr.Click += (_, _) => Visitar(txtUrl.Text);
        txtUrl.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { Visitar(txtUrl.Text); e.SuppressKeyPress = true; } };

        var tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, Padding = new Padding(6) };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        tabla.Controls.Add(Grupo("Página actual", lblPagina), 0, 0);
        tabla.Controls.Add(Grupo("Pila ATRÁS (tope arriba)", lstAtras), 1, 0);
        tabla.Controls.Add(Grupo("Pila ADELANTE (tope arriba)", lstAdelante), 2, 0);
        var bit = Grupo("Bitácora de operaciones", lstBitNav);
        tabla.Controls.Add(bit, 0, 1);
        tabla.SetColumnSpan(bit, 3);
        p.Controls.Add(tabla);
        p.Controls.Add(barra);
        return p;
    }

    private void Visitar(string url)
    {
        try { nav.Visitar(url); }
        catch (ArgumentException ex) { MessageBox.Show(ex.Message, "Dirección no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        RefrescarNavegador();
    }

    private void RefrescarNavegador()
    {
        txtUrl.Text = nav.Actual.Url;
        lblPagina.Text = nav.Actual.Url.Replace("https://", "") + "\n\n" + $"Atrás: {nav.Atras.Count()}   ·   Adelante: {nav.Adelante.Count()}";
        btnAtras.Enabled = nav.PuedeAtras;
        btnAdelante.Enabled = nav.PuedeAdelante;
        lstAtras.DataSource = nav.Atras.Select(x => x.ToString()).ToList();
        lstAdelante.DataSource = nav.Adelante.Select(x => x.ToString()).ToList();
        lstBitNav.DataSource = nav.Bitacora.Reverse().ToList();
    }

    // ===================================================== Torre de control
    private TabPage PestanaTorre()
    {
        var p = new TabPage("Torre de control (cola de prioridad)");
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 84, Padding = new Padding(6) };
        barra.Controls.AddRange(new Control[] { btnIniciar, btnPaso, btnEmergencia, btnReiniciar, chkPrioridad });
        barra.SetFlowBreak(chkPrioridad, true);
        barra.Controls.Add(lblPista);
        lvCola.Columns.Add("#", 40); lvCola.Columns.Add("Vuelo", 80); lvCola.Columns.Add("Operación", 210); lvCola.Columns.Add("Prioridad", 80); lvCola.Columns.Add("Solicitó (min)", 110);

        btnIniciar.Click += (_, _) => { timer.Enabled = !timer.Enabled; btnIniciar.Text = timer.Enabled ? "Pausar" : "Iniciar"; };
        btnPaso.Click += (_, _) => { torre.Tick(); RefrescarTorre(); };
        btnEmergencia.Click += (_, _) => { torre.Solicitar(TipoOperacion.Emergencia); RefrescarTorre(); };
        btnReiniciar.Click += (_, _) => Reiniciar();
        chkPrioridad.CheckedChanged += (_, _) => Reiniciar();
        timer.Tick += (_, _) => { torre.Tick(); RefrescarTorre(); };

        var tabla = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(6) };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        tabla.Controls.Add(Grupo("Cola de espera (en orden de salida)", lvCola), 0, 0);
        tabla.Controls.Add(Grupo("Estadísticas de espera (minutos)", gridEst), 1, 0);
        var bit = Grupo("Bitácora de la torre", lstBitTorre);
        tabla.Controls.Add(bit, 0, 1);
        tabla.SetColumnSpan(bit, 2);
        p.Controls.Add(tabla);
        p.Controls.Add(barra);
        return p;
    }

    private void Reiniciar()
    {
        timer.Stop(); btnIniciar.Text = "Iniciar";
        torre = new TorreControl(2026, chkPrioridad.Checked);
        RefrescarTorre();
    }

    private void RefrescarTorre()
    {
        lblPista.Text = $"Minuto {torre.Minuto}   ·   Pista: {(torre.EnPista is null ? "libre" : torre.EnPista.Vuelo + " (" + Avion.Nombre(torre.EnPista.Tipo) + ")")}   ·   En espera: {torre.EnEspera}   ·   Atendidos: {torre.Atendidos.Count}";
        lvCola.BeginUpdate();
        lvCola.Items.Clear();
        int i = 1;
        foreach (var (a, pr) in torre.ColaEnOrden)
        {
            var it = new ListViewItem(new[] { (i++).ToString(), a.Vuelo, Avion.Nombre(a.Tipo), pr.ToString(), a.MinutoSolicitud.ToString() });
            it.BackColor = a.Tipo switch
            {
                TipoOperacion.Emergencia => Color.FromArgb(255, 205, 210),
                TipoOperacion.AterrizajeCombustibleBajo => Color.FromArgb(255, 236, 179),
                TipoOperacion.Aterrizaje => Color.FromArgb(225, 240, 255),
                _ => Color.White,
            };
            lvCola.Items.Add(it);
        }
        lvCola.EndUpdate();
        gridEst.DataSource = torre.Estadisticas().Select(e => new
        {
            Operación = Avion.Nombre(e.Tipo), e.Atendidos, Promedio = e.EsperaPromedio.ToString("F1"), Máxima = e.EsperaMaxima
        }).ToList();
        lstBitTorre.DataSource = Enumerable.Reverse(torre.Bitacora).Take(200).ToList();
    }

    // ===================================================== Pruebas
    private TabPage PestanaPruebas()
    {
        var p = new TabPage("Pruebas");
        var b = new Button { Text = "Ejecutar pruebas", Width = 150, Height = 30 };
        b.Click += (_, _) => EjecutarPruebas();
        var barra = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(6) };
        barra.Controls.Add(b);
        p.Controls.Add(lstPruebas);
        p.Controls.Add(barra);
        return p;
    }

    private void EjecutarPruebas()
    {
        lstPruebas.Items.Clear();
        foreach (var l in Pruebas.Ejecutar(out _)) lstPruebas.Items.Add(l);
    }

    // ===================================================== Capturas
    public static void GenerarCapturas(string carpeta)
    {
        Directory.CreateDirectory(carpeta);
        using var f = new FormPrincipal();
        f.Show();
        foreach (var s in new[] { "tecnm.mx", "github.com", "learn.microsoft.com", "wikipedia.org" }) f.nav.Visitar(s);
        f.nav.Retroceder(); f.nav.Retroceder();
        f.RefrescarNavegador();
        Guardar(f, 0, Path.Combine(carpeta, "01_navegador.png"));
        for (int m = 0; m < 45; m++) f.torre.Tick(0.9);
        f.torre.Solicitar(TipoOperacion.Emergencia);
        f.RefrescarTorre();
        Guardar(f, 1, Path.Combine(carpeta, "02_torre_prioridad.png"));
        f.EjecutarPruebas();
        Guardar(f, 2, Path.Combine(carpeta, "03_pruebas.png"));
        f.Close();
    }

    private static void Guardar(FormPrincipal f, int i, string archivo)
    {
        f.tabs.SelectedIndex = i; f.Refresh(); Application.DoEvents();
        using var bmp = new Bitmap(f.Width, f.Height);
        f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
        bmp.Save(archivo);
    }
}
