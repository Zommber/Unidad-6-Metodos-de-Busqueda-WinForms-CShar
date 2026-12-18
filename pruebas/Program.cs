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
