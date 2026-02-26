using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosBusqueda
{
    internal class BusquedaBinaria
    {
        public int Buscar(int[] arreglo, int valor)
        {
            int izquierda = 0;
            int derecha = arreglo.Length - 1;
            int comparaciones = 0;  

            while (izquierda <= derecha)
            {
                comparaciones++;   

                int medio = (izquierda + derecha) / 2;

                if (arreglo[medio] == valor)
                {
                    Console.WriteLine("Comparaciones Binaria: " + comparaciones);
                    return medio;
                }
                else if (arreglo[medio] < valor)
                {
                    izquierda = medio + 1;
                }
                else
                {
                    derecha = medio - 1;
                }
            }

            Console.WriteLine("Comparaciones Binaria: " + comparaciones);
            return -1;
        }
    }
}
