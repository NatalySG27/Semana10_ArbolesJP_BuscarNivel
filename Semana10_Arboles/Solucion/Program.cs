using System;
using System.Collections.Generic;
using System.Text;
using Clases;

namespace Solucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arbol ab = new Arbol();
            Random r = new Random();

            int op = 0;
            do
            {
                Console.Clear();
                Console.WriteLine("========MENU========");
                Console.WriteLine("1. Mostrar todo");
                Console.WriteLine("2. Buscar por nivel");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("0. Salir");
                Console.Write("Ingrese una opción: ");
                try
                {
                    op = int.Parse(Console.ReadLine());

                    switch (op)
                    {
                        case 0:
                            Console.WriteLine("Saliendo...");
                            break;
                        case 1:
                            Console.WriteLine("Generando 20 números aleatorios...");
                            for (int i = 0; i < 20; i++)
                            {
                                int num = r.Next(1, 1001);
                                Console.WriteLine(num);
                                ab.Insertar(ref ab.Raiz_Prin, num);
                            }
                            ab.Mostrar(ab.Raiz_Prin, 0); //indica que el nivel inicia en cero
                            break;
                        case 2:
                            Console.Write("Ingrese nivel a buscar: ");
                            int re = int.Parse(Console.ReadLine());
                            ab.Buscar(ab.Raiz_Prin, re);
                            break;
                        case 3:
                            Console.Write("Ingrese elemento a eliminar: ");
                            int ri = int.Parse(Console.ReadLine());
                            ab.Eliminar(ref ab.Raiz_Prin, ri);
                            Console.WriteLine();
                            ab.Mostrar(ab.Raiz_Prin, 0);
                            break;
                        default:
                            Console.WriteLine("Opción no válida");
                            break;
                    }
                    Console.ReadKey();
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error" + e);
                    op = 1;
                }

            }while (op != 0);
        }
    }
}
