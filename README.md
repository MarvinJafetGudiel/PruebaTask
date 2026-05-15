# Programación Concurrente en C#

# Link a drive (teoría y pruebas)
https://drive.google.com/drive/folders/1rMyhuZFkkaDjwpBx6nxsTGYTJauujlVG?usp=sharing


## Descripción de la tarea

La tarea consiste en una prueba de concepto desarrollada en C# para demostrar el funcionamiento de:

- Threads
- Task
- async y await
- Paralelización de tareas
- Colecciones concurrentes

El programa simula empleados trabajando simultáneamente utilizando programación asincrónica y tareas paralelas.

# Funcionamiento del programa

El programa:

1. Simula empleados trabajando simultáneamente.
2. Cada empleado ejecuta una tarea diferente.
3. Las tareas se ejecutan en paralelo.
4. Los resultados se almacenan utilizando `ConcurrentDictionary`.
5. El programa espera a que todas las tareas finalicen.
6. Finalmente muestra los resultados en consola.

