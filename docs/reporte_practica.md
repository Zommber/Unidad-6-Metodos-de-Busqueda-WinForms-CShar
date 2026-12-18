# Reporte de práctica en C#

## Objetivo
Comparar las búsquedas secuencial, binaria y por tabla hash mediante conteos de comparaciones e iteraciones.

## Método
El experimento genera enteros únicos para N = 100, 1 000, 10 000 y 50 000. Para cada tamaño realiza cinco repeticiones con semillas 6102 + N + índice de repetición. En cada repetición consulta 20 claves presentes y 20 ausentes. Los tres métodos reciben las mismas consultas. La binaria usa una copia ordenada. La tabla hash usa módulo y sondeo lineal con capacidad igual a la menor potencia de dos mayor o igual a 2N.

Una comparación es la inspección lógica de una clave. Una iteración es una posición inspeccionada. Una celda vacía de hash suma una iteración y cero comparaciones. Los costos de preparación quedan fuera del conteo.

## Resultados
La tabla completa está en resultados_csharp.csv. Para N = 50 000 y claves ausentes, la secuencial requirió 50 000 comparaciones, la binaria 15,69 y hash 1,16 en promedio. Hash inspeccionó 2,16 posiciones en promedio.

## Conclusiones
La secuencial recorrió todo el arreglo cuando la clave faltaba. La binaria redujo el intervalo en cada paso. Hash registró pocos pasos en estos conjuntos. Su rendimiento depende de la dispersión y de la carga. El experimento no mide tiempo de reloj ni memoria real.

## Reproducción
Desde la raíz, ejecutar dotnet run --project pruebas/Pruebas.csproj -c Release -- --experimento resultados.csv
