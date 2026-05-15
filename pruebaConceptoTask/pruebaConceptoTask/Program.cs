using System;
using System.Threading.Tasks;
using System.Collections.Concurrent;

class Program
{
    static ConcurrentDictionary<int, string> resultados =
        new ConcurrentDictionary<int, string>();

    static async Task Main()
    {
        Console.WriteLine("Inicio del programa\n");

        Task empleado1 = Trabajar(1, "Alexis", 3000);
        Task empleado2 = Trabajar(2, "Alejandra", 2000);
        Task empleado3 = Trabajar(3, "Daniel", 4000);

        await Task.WhenAll(empleado1, empleado2, empleado3);

        Console.WriteLine("\nTodos los empleados han terminado\n");

        Console.WriteLine("Resultados:");

        foreach (var dato in resultados)
        {
            Console.WriteLine($"ID: {dato.Key} Nombre: {dato.Value}");
        }

        Console.WriteLine("\n Programa Finalizado");
        Console.ReadKey();
    }

    static async Task Trabajar(int id, string nombre, int tiempo)
    {
        Console.WriteLine($"{nombre} comenzó a trabajar");

        await Task.Delay(tiempo);

        resultados.TryAdd(id, nombre);

        Console.WriteLine($"{nombre} terminó");
    }
}