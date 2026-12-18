# Laboratorio de búsquedas

Aplicación Windows Forms en C# para comparar búsquedas secuencial, binaria y mediante tabla hash.

## Requisitos
- Windows y .NET 8 SDK.
- Opcionalmente, Visual Studio con la carga de trabajo de desarrollo de escritorio con .NET.

## Ejecutar
Desde la raíz del repositorio:

    dotnet run --project src/BusquedasWinForms.csproj

Selecciona la cantidad de datos y pulsa Generar datos. Escribe una clave y pulsa Buscar. Elegir presente coloca una clave existente en el campo. Evaluar 100 consultas compara 50 claves presentes y 50 ausentes sobre el conjunto actual. La tabla muestra promedios por consulta.

## Métricas
Una comparación es la inspección lógica de una clave. Una iteración es una posición inspeccionada. En hash, una celda vacía termina la búsqueda y suma una iteración sin comparación. La tabla usa dispersión por módulo y sondeo lineal. Los datos generados son enteros únicos. La preparación de estructuras queda fuera de las métricas de consulta.

## Pruebas
    dotnet run --project pruebas/Pruebas.csproj

Las pruebas comprueban claves presentes, ausentes, negativas, colisiones y colecciones vacías.

## Capturas
La carpeta docs/capturas contiene vistas de la interfaz. Para regenerarlas después de compilar, ejecuta la aplicación con el argumento --captura seguido de una carpeta de destino. La aplicación guarda tres imágenes y se cierra.

Para reproducir el experimento y generar un CSV:

    dotnet run --project pruebas/Pruebas.csproj -c Release -- --experimento resultados.csv

El reporte y los resultados medidos están en docs/.

## Visual Studio y diseñador de Windows Forms
Abre BusquedasWinForms.sln en Visual Studio. En el Explorador de soluciones, haz clic derecho en src/Form1.cs y selecciona Ver diseñador. La interfaz está en Form1.Designer.cs y los eventos en Form1.cs. Establece BusquedasWinForms como proyecto de inicio para ejecutar la aplicación.
