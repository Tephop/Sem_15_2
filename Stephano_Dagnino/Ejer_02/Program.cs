using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejer_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el tamaño de la matriz: ");
            int t=int.Parse(Console.ReadLine());

            int[,] matriz = new int[t, t];
            int[,] transpuesta=new int[t, t];
            Random rnd=new Random();

            Console.WriteLine("\nMatriz aleatoria: ");
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    matriz[i, j] = rnd.Next(40, 51);
                    Console.Write(matriz[i, j]+"\t");
                }
                Console.WriteLine();
            }
            Console.WriteLine("\nMatriz transpuesta: ");
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    transpuesta[i, j] = matriz[j,i];
                    Console.Write(transpuesta[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
