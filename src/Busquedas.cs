namespace BusquedasWinForms;

public readonly record struct Resultado(bool Encontrado, int Comparaciones, int Iteraciones);

public static class Busquedas
{
    public static Resultado Secuencial(int[] datos, int clave)
    {
        for (int i = 0; i < datos.Length; i++)
            if (datos[i] == clave) return new(true, i + 1, i + 1);
        return new(false, datos.Length, datos.Length);
    }

    // El arreglo debe estar ordenado de menor a mayor.
    public static Resultado Binaria(int[] ordenados, int clave)
    {
        int izquierda = 0, derecha = ordenados.Length - 1, pasos = 0;
        while (izquierda <= derecha)
        {
            int medio = izquierda + (derecha - izquierda) / 2;
            pasos++;
            if (ordenados[medio] == clave) return new(true, pasos, pasos);
            if (ordenados[medio] < clave) izquierda = medio + 1;
            else derecha = medio - 1;
        }
        return new(false, pasos, pasos);
    }
}

public sealed class TablaHash
{
    private readonly int?[] celdas;
    public int Capacidad => celdas.Length;
    public int Colisiones { get; private set; }

    public TablaHash(int[] datos)
    {
        int m = 1;
        while (m < 2 * datos.Length) m *= 2;
        celdas = new int?[m];
        foreach (int clave in datos)
        {
            int indice = Dispersar(clave);
            if (celdas[indice].HasValue) Colisiones++;
            while (celdas[indice].HasValue)
            {
                if (celdas[indice] == clave) throw new ArgumentException("Clave repetida");
                indice = (indice + 1) % Capacidad;
            }
            celdas[indice] = clave;
        }
    }

    private int Dispersar(int clave) => (int)(((long)clave % Capacidad + Capacidad) % Capacidad);

    public Resultado Buscar(int clave)
    {
        int indice = Dispersar(clave), comparaciones = 0;
        for (int sonda = 1; sonda <= Capacidad; sonda++)
        {
            if (!celdas[indice].HasValue) return new(false, comparaciones, sonda);
            comparaciones++;
            if (celdas[indice] == clave) return new(true, comparaciones, sonda);
            indice = (indice + 1) % Capacidad;
        }
        return new(false, comparaciones, Capacidad);
    }
}
