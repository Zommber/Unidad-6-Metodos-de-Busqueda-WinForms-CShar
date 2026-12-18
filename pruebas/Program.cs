using BusquedasWinForms;

int[] datos = [10, 17, 24, -3, 5];
int[] ordenados = datos.OrderBy(x => x).ToArray();
var tabla = new TablaHash(datos);
foreach (int clave in datos.Concat(new[] { 0, 99, -100 }))
{
    bool esperado = datos.Contains(clave);
    var resultados = new[] {
        Busquedas.Secuencial(datos, clave),
        Busquedas.Binaria(ordenados, clave),
        tabla.Buscar(clave)
    };
    if (resultados.Any(r => r.Encontrado != esperado ||
        r.Comparaciones < 0 || r.Iteraciones < r.Comparaciones))
        throw new Exception($"Resultado incorrecto para {clave}");
}
var vacia = new TablaHash([]);
if (vacia.Buscar(1).Encontrado || Busquedas.Binaria([], 1).Encontrado ||
    Busquedas.Secuencial([], 1).Encontrado)
    throw new Exception("Fallo con colección vacía");
Console.WriteLine("Pruebas correctas: presentes, ausentes, negativos y colección vacía.");

if (args.Length == 2 && args[0] == "--experimento")
{
    var lineas = new List<string> { "N,Metodo,Tipo,Consultas,Comparaciones,Iteraciones" };
    foreach (int n in new[] { 100, 1000, 10000, 50000 })
    {
        var totales = new Dictionary<(string, string), (long c, long i, int n)>();
        for (int repeticion = 0; repeticion < 5; repeticion++)
        {
            var rng = new Random(6102 + n + repeticion);
            var vistos = new HashSet<int>();
            var lista = new List<int>();
            while (lista.Count < n)
            {
                int k = rng.Next(n * 100);
                if (vistos.Add(k)) lista.Add(k);
            }
            int[] valores = lista.ToArray();
            int[] orden = valores.OrderBy(x => x).ToArray();
            var hash = new TablaHash(valores);
            for (int q = 0; q < 40; q++)
            {
                bool presente = q < 20;
                int clave;
                if (presente) clave = valores[rng.Next(n)];
                else do { clave = rng.Next(n * 100); } while (vistos.Contains(clave));
                var resultados = new[] { Busquedas.Secuencial(valores, clave),
                    Busquedas.Binaria(orden, clave), hash.Buscar(clave) };
                string[] metodos = ["Secuencial", "Binaria", "Hash"];
                for (int m = 0; m < 3; m++)
                {
                    if (resultados[m].Encontrado != presente) throw new Exception("Consulta incorrecta");
                    var llave = (metodos[m], presente ? "Presente" : "Ausente");
                    totales.TryGetValue(llave, out var anterior);
                    totales[llave] = (anterior.c + resultados[m].Comparaciones,
                        anterior.i + resultados[m].Iteraciones, anterior.n + 1);
                }
            }
        }
        foreach (var (llave, valor) in totales)
        {
            var cultura = System.Globalization.CultureInfo.InvariantCulture;
            lineas.Add(string.Join(",", n, llave.Item1, llave.Item2, valor.n,
                (valor.c / (double)valor.n).ToString("F2", cultura),
                (valor.i / (double)valor.n).ToString("F2", cultura)));
        }
    }
    File.WriteAllLines(args[1], lineas);
    Console.WriteLine("Resultados guardados en " + args[1]);
}
