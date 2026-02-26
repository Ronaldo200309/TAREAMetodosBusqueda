
using System;
using MetodosBusqueda;


class Program
{
    static void Main(string[] args)
    {
        int[] numeros = { 2, 5, 8, 12, 16, 23, 38, 45, 56, 72 };
        BusquedaLineal bl = new BusquedaLineal();
        BusquedaBinaria bb = new BusquedaBinaria();

        string opcion = "si";

        while (opcion == "si")
        {
            Console.WriteLine("Ingresa el número que deseas buscar:");
        int valor = int.Parse(Console.ReadLine());



        int resultadoLineal = bl.Buscar(numeros, valor);
        int resultadoBinario = bb.Buscar(numeros, valor);

        if (resultadoLineal != -1)
            Console.WriteLine("Búsqueda Lineal: Encontrado en posición " + resultadoLineal);
        else
            Console.WriteLine("Búsqueda Lineal: No encontrado");

        if (resultadoBinario != -1)
            Console.WriteLine("Búsqueda Binaria: Encontrado en posición " + resultadoBinario);
        else
            Console.WriteLine("Búsqueda Binaria: No encontrado");

            Console.WriteLine("\n¿Deseas hacer otra búsqueda? (si/no)");
            opcion = Console.ReadLine().ToLower();
        }
        
        Console.ReadLine();
    }
}

