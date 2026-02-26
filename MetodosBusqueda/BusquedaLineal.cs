using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosBusqueda
{
    internal class BusquedaLineal
    {
        public int Buscar(int[] arreglo, int valor)
        {
            int comparaciones = 0;   

            for (int i = 0; i < arreglo.Length; i++)
            {
                comparaciones++;   

                if (arreglo[i] == valor)
                {
                    Console.WriteLine("Comparaciones Lineal: " + comparaciones);
                    return i;
                }
            }

            Console.WriteLine("Comparaciones Lineal: " + comparaciones);
            return -1;
        }
    }
}
