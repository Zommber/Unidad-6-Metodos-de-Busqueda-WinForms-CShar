GUION POR DIAPOSITIVA
Mantén la cámara visible en la esquina inferior derecha durante la grabación.

Diapositiva 1 · Métodos de búsqueda
En pantalla: Muestra la diapositiva correspondiente.
Narración: En esta presentación explicaré cómo funcionan las búsquedas secuencial, binaria y mediante tablas hash. Compararé sus requisitos y costos.

Diapositiva 2 · ¿Qué significa buscar una clave?
En pantalla: Muestra la diapositiva correspondiente.
Narración: Buscar consiste en comprobar si una clave está en una colección. Podemos contar cuántas posiciones inspeccionamos para comparar los métodos.

Diapositiva 3 · Búsqueda secuencial
En pantalla: Muestra la diapositiva correspondiente.
Narración: La búsqueda secuencial recorre la colección uno a uno. En este ejemplo encuentra 15 en la tercera comparación. Si la clave no aparece, revisa todos los elementos.

Diapositiva 4 · Búsqueda binaria
En pantalla: Muestra la diapositiva correspondiente.
Narración: La búsqueda binaria compara con el elemento central y descarta la mitad que no puede contener la clave. Para buscar 21 empezamos en 15 y seguimos a la derecha. El arreglo debe estar ordenado.

Diapositiva 5 · Tabla hash
En pantalla: Muestra la diapositiva correspondiente.
Narración: Una tabla hash calcula un índice a partir de la clave. Con el módulo siete, diez y diecisiete llegan al mismo índice. Esa coincidencia se llama colisión.

Diapositiva 6 · Resolución de colisiones
En pantalla: Muestra la diapositiva correspondiente.
Narración: En el encadenamiento, las claves que comparten índice se guardan juntas. El sondeo lineal prueba posiciones consecutivas. También existen el sondeo cuadrático y la doble dispersión.

Diapositiva 7 · Comparación de costos
En pantalla: Muestra la diapositiva correspondiente.
Narración: La secuencial crece linealmente. La binaria reduce el intervalo a la mitad en cada paso. Hash puede mantener pocas inspecciones si la dispersión es buena. La tabla ocupa espacio adicional y puede tener colisiones.

Diapositiva 8 · Elección del método
En pantalla: Muestra la diapositiva correspondiente.
Narración: Para pocos datos, la secuencial es sencilla. Si los datos ya están ordenados, la binaria ofrece pocos pasos. Hash resulta útil para consultas exactas frecuentes. Consulté las secciones de búsqueda y tablas hash de Princeton para esta comparación.

