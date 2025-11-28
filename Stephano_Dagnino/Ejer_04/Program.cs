using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejer_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti;
            do
            {
                Console.WriteLine("SISTEMA DE REGISTRO DE PRODUCTOS\n");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Modificar");
                Console.WriteLine("0. Salir");

                Console.WriteLine("\nIngrese opcion: ");
                int opc = int.Parse(Console.ReadLine());

                switch(opc)
                {
                    case 0:return;
                    case 1:registrar();
                        break;
                    case 2:mostrar();
                        break;
                    case 3:modificar();
                        break;
                }
                Console.Write("\nPara regresar al menu(si): ");
                conti = Console.ReadLine();
            } while (conti == "si");
        }
        static string[,] productos = new string[0, 3];
        static int cant = 0;

        static void redimensionar(int t)
        {
            string[,] nuevo= new string[t, 3];

            for(int i = 0; i < cant; i++)
            {
                for(int j = 0; j < nuevo.GetLength(1); j++)
                {
                    nuevo[i,j]=productos[i,j];
                }
            }
            productos = nuevo;
        }
        static void registrar()
        {
            redimensionar(cant+1);
            Console.Write("Nombre producto: ");
            productos[cant,0]=Console.ReadLine();
            Console.Write("Ingrese stock del producto: ");
            productos[cant,1]=Console.ReadLine();
            Console.Write("Ingrese el precio del producto: ");
            productos[cant,2]=Console.ReadLine();
            cant++;
            Console.WriteLine("\nProducto registrado.");
        }
        static void mostrar()
        {
            for(int i=0;i<cant;i++)
            {
                Console.WriteLine("\nProducto N° " + (i + 1));
                Console.WriteLine("Nombre: " + productos[i,0]);
                Console.WriteLine("Stock: "+productos[i,1]);
                Console.WriteLine("Precio: " + productos[i, 2]);
            }
        }
        static void modificar()
        {
            Console.Write("Ingrese numero de producto: ");
            int indice = int.Parse(Console.ReadLine()) - 1;

            if (indice >= 0 && indice < cant)
            {
                Console.Write("Ingrese nuevo nombre: ");
                productos[indice,0]=Console.ReadLine();
                Console.Write("Ingrese nuevo stock: ");
                productos[indice, 1] = Console.ReadLine();
                Console.Write("Ingrese nuevo precio: ");
                productos[indice, 2] = Console.ReadLine();
            }
            else Console.WriteLine("\nProducto no existe");
        }
    }
}
