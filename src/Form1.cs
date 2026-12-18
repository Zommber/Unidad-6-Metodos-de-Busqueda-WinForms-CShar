namespace BusquedasWinForms;

public partial class Form1 : Form
{
    private int[] datos = [], ordenados = [];
    private TablaHash tabla = new([]);
    private readonly Random azar = new(6102);

    public Form1()
    {
        InitializeComponent();
        tamanos.Items.AddRange(new object[] { 100, 1000, 10000, 50000 });
        tamanos.SelectedIndex = 1;
        generarBoton.Click += (_, _) => Generar();
        buscarBoton.Click += (_, _) => Buscar();
        presenteBoton.Click += (_, _) => {
            if (datos.Length > 0) clave.Text = datos[azar.Next(datos.Length)].ToString();
        };
        evaluarBoton.Click += (_, _) => Evaluar();
        Shown += (_, _) => Generar();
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
