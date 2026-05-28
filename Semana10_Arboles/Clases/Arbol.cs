using System;
using System.Collections.Generic;
using System.Text;

namespace Clases
{
    public class Arbol
    {
        public Nodo Raiz_Prin = null;

        public void Insertar(ref Nodo raiz, int d)
        {
            if (raiz == null)
            {

                Nodo nuevo = new Nodo();
                nuevo.dato = d;
                raiz = nuevo;
            }
            else
            {
                if (d < raiz.dato)
                {
                    Insertar(ref raiz.izq, d);
                }
                else if (d > raiz.dato)
                {
                    Insertar(ref raiz.der, d);
                }
                else
                {
                    Console.WriteLine("Dato duplicado");
                }
            }
        }

        public void Mostrar(Nodo raiz, int nivel)
        {
            if (raiz != null)
            {
                Mostrar(raiz.der, nivel + 1);
                for (int i = 0; i < nivel; i++)
                {

                    Console.Write("         ");
                }
                Console.WriteLine("Nivel " + nivel + " -> " + raiz.dato);
                Mostrar(raiz.izq, nivel + 1);
            }
        }

        public void Buscar(Nodo raiz, int nivel)
        {
            if (raiz == null)
            {
                return;
            }
            else //recorre
            {
                if (nivel == 0)
                {
                    Console.Write(raiz.dato + "   ");
                    return;
                }
                Buscar(raiz.izq, nivel - 1);
                Buscar(raiz.der, nivel - 1);
            }
        }

        public bool Eliminar(ref Nodo raiz, int dato)
        {
            if (raiz == null)
            {
                return false;
            }

            // Nodo encontrado
            if (raiz.dato == dato)
            {
                // Hoja
                if (raiz.izq == null && raiz.der == null)
                {
                    raiz = null;
                }

                // Hijo izquierdo
                else if (raiz.der == null)
                {
                    raiz = raiz.izq;
                }

                // Hijo derecho
                else if (raiz.izq == null)
                {
                    raiz = raiz.der;
                }

                // Dos hijos
                else
                {
                    Nodo rem = Reemplazo(raiz.izq);

                    raiz.dato = rem.dato;

                    Eliminar(ref raiz.izq, rem.dato);
                }

                Console.WriteLine("Nodo eliminado");

                return true;
            }

            // Busca izquierda
            if (Eliminar(ref raiz.izq, dato))
            {
                return true;
            }

            // Busca derecha
            if (Eliminar(ref raiz.der, dato))
            {
                return true;
            }

            return false;
        }

        public Nodo Reemplazo(Nodo raiz)
        {
            while (raiz.der != null)
            {
                raiz = raiz.der;
            }

            return raiz;
        }
    }
}
