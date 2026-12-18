namespace BusquedasWinForms;

public sealed class Form1 : Form
{
    private readonly ComboBox tamanos = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 105 };
    private readonly TextBox clave = new() { Width = 130 };
    private readonly DataGridView datosGrid = CrearGrid();
    private readonly DataGridView resultadosGrid = CrearGrid();
    private readonly Label estado = new() { AutoSize = true, ForeColor = Color.FromArgb(8, 106, 115) };
    private int[] datos = [], ordenados = [];
    private TablaHash tabla = new([]);
    private readonly Random azar = new(6102);
    private static readonly Color Marino = Color.FromArgb(23, 54, 83);
    private static readonly Color Verde = Color.FromArgb(8, 127, 140);

    public Form1()
    {
        Text = "Laboratorio de búsquedas | Unidad 6";
        ClientSize = new Size(1050, 680);
        MinimumSize = new Size(850, 570);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(244, 247, 249);
        var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        Controls.Add(raiz);

        var cabecera = new Panel { Dock = DockStyle.Fill, BackColor = Marino, Padding = new Padding(20, 10, 10, 5) };
        cabecera.Controls.Add(new Label { Text = "Laboratorio de búsquedas", ForeColor = Color.White,
            Font = new Font("Segoe UI", 21, FontStyle.Bold), AutoSize = true, Location = new Point(20, 7) });
        cabecera.Controls.Add(new Label { Text = "Unidad 6  |  Comparación de métodos", ForeColor = Color.LightCyan,
            AutoSize = true, Location = new Point(22, 51) });
        raiz.Controls.Add(cabecera, 0, 0);

        var controles = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(15, 8, 5, 2),
            WrapContents = true, BackColor = Color.White, AutoScroll = true };
        controles.Controls.Add(new Label { Text = "Cantidad de datos", AutoSize = true, Margin = new Padding(3, 9, 3, 3) });
        tamanos.Items.AddRange(new object[] { 100, 1000, 10000, 50000 });
        tamanos.SelectedIndex = 1;
        controles.Controls.Add(tamanos);
        controles.Controls.Add(Boton("Generar datos", (_, _) => Generar()));
        controles.Controls.Add(new Label { Text = "Clave", AutoSize = true, Margin = new Padding(10, 9, 3, 3) });
        controles.Controls.Add(clave);
        controles.Controls.Add(Boton("Buscar", (_, _) => Buscar()));
        controles.Controls.Add(Boton("Elegir presente", (_, _) => { if (datos.Length > 0) clave.Text = datos[azar.Next(datos.Length)].ToString(); }));
        controles.Controls.Add(Boton("Evaluar 100 consultas", (_, _) => Evaluar()));
        raiz.Controls.Add(controles, 0, 1);

        var cuerpo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(15, 12, 15, 8) };
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        cuerpo.Controls.Add(Seccion("Datos generados (primeros 100)", datosGrid), 0, 0);
        cuerpo.Controls.Add(Seccion("Resultados de la búsqueda", resultadosGrid), 1, 0);
        raiz.Controls.Add(cuerpo, 0, 2);
        estado.Margin = new Padding(18, 7, 0, 0);
        raiz.Controls.Add(estado, 0, 3);
        Shown += (_, _) => Generar();
    }

    private static Button Boton(string texto, EventHandler accion)
    {
        var b = new Button { Text = texto, AutoSize = true, Height = 32, FlatStyle = FlatStyle.Flat,
            BackColor = Verde, ForeColor = Color.White, Margin = new Padding(4) };
        b.FlatAppearance.BorderSize = 0;
        b.Click += accion;
        return b;
    }

    private static DataGridView CrearGrid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
        AllowUserToDeleteRows = false, RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle,
        EnableHeadersVisualStyles = false,
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Marino, ForeColor = Color.White },
        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(234, 243, 244) },
        SelectionMode = DataGridViewSelectionMode.FullRowSelect
    };

    private static Control Seccion(string titulo, Control contenido)
    {
        var p = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, Padding = new Padding(4) };
        p.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        p.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        p.Controls.Add(new Label { Text = titulo, Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Marino, Dock = DockStyle.Fill });
        p.Controls.Add(contenido);
        return p;
    }

    private void Generar()
    {
        int n = (int)(tamanos.SelectedItem ?? 1000);
        var rng = new Random(6102 + n);
        var vistos = new HashSet<int>();
        var lista = new List<int>(n);
        while (lista.Count < n)
        {
            int valor = rng.Next(n * 100);
            if (vistos.Add(valor)) lista.Add(valor);
        }
        datos = lista.ToArray();
        ordenados = datos.OrderBy(x => x).ToArray();
        tabla = new TablaHash(datos);
        datosGrid.Columns.Clear();
        datosGrid.Columns.Add("Posicion", "Posición");
        datosGrid.Columns.Add("Valor", "Valor");
        for (int i = 0; i < Math.Min(100, n); i++) datosGrid.Rows.Add(i + 1, datos[i]);
        clave.Text = datos[0].ToString();
        Buscar();
    }

    private void PrepararResultados(bool promedio)
    {
        resultadosGrid.Rows.Clear();
        resultadosGrid.Columns.Clear();
        resultadosGrid.Columns.Add("Metodo", "Método");
        resultadosGrid.Columns.Add("Estado", promedio ? "Aciertos" : "Resultado");
        resultadosGrid.Columns.Add("Comparaciones", promedio ? "Comp. promedio" : "Comparaciones");
        resultadosGrid.Columns.Add("Iteraciones", promedio ? "Iter. promedio" : "Iteraciones");
    }

    private Resultado[] Consultar(int k) =>
        [Busquedas.Secuencial(datos, k), Busquedas.Binaria(ordenados, k), tabla.Buscar(k)];

    private void Buscar()
    {
        if (!int.TryParse(clave.Text, out int k))
        {
            MessageBox.Show("Escribe una clave entera.", "Clave", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        PrepararResultados(false);
        string[] nombres = ["Secuencial", "Binaria", "Hash"];
        var resultados = Consultar(k);
        for (int i = 0; i < 3; i++)
            resultadosGrid.Rows.Add(nombres[i], resultados[i].Encontrado ? "Encontrado" : "Ausente",
                resultados[i].Comparaciones, resultados[i].Iteraciones);
        estado.Text = $"N = {datos.Length}   |   Tabla hash: {tabla.Capacidad} posiciones   |   Colisiones iniciales: {tabla.Colisiones}";
    }

    private void Evaluar()
    {
        if (datos.Length == 0) return;
        PrepararResultados(true);
        int[] comp = new int[3], pasos = new int[3], aciertos = new int[3];
        var presentes = datos.ToHashSet();
        for (int q = 0; q < 100; q++)
        {
            int k;
            if (q < 50) k = datos[azar.Next(datos.Length)];
            else { do { k = azar.Next(datos.Length * 100); } while (presentes.Contains(k)); }
            var r = Consultar(k);
            for (int i = 0; i < 3; i++)
            {
                comp[i] += r[i].Comparaciones;
                pasos[i] += r[i].Iteraciones;
                if (r[i].Encontrado) aciertos[i]++;
            }
        }
        string[] nombres = ["Secuencial", "Binaria", "Hash"];
        for (int i = 0; i < 3; i++)
            resultadosGrid.Rows.Add(nombres[i], $"{aciertos[i]}/100", (comp[i] / 100.0).ToString("F2"),
                (pasos[i] / 100.0).ToString("F2"));
        estado.Text = $"Evaluación con N = {datos.Length}  |  50 claves presentes y 50 ausentes  |  Promedios por consulta";
    }

    public async Task CapturarDemostracion(string carpeta)
    {
        Directory.CreateDirectory(carpeta);
        await Task.Delay(600);
        Guardar("01_busqueda");
        clave.Text = "-1";
        Buscar();
        await Task.Delay(300);
        Guardar("02_ausente");
        Evaluar();
        await Task.Delay(300);
        Guardar("03_evaluacion");
        Close();

        void Guardar(string nombre)
        {
            using var imagen = new Bitmap(Width, Height);
            DrawToBitmap(imagen, new Rectangle(0, 0, Width, Height));
            imagen.Save(Path.Combine(carpeta, nombre + ".png"), System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
