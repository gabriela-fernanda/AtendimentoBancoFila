using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendimentoBancoFila
{
    public class Fila
    {
        Cliente head;
        Cliente tail;
        public void CriarFila()
        {
            Cliente head = null;
            Cliente tail = head;
        }

        public bool FilaVazia()
        {
            if (head == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Enfileirar(Cliente c)
        {
            if (FilaVazia())
            {
                head = c;
                tail = c;
            }
            else
            {
                tail.Proximo = c;
                tail = c;
            }
        }

        public Cliente Desinfileirar()
        {
            if (FilaVazia())
            {
                Console.WriteLine("\nFila vazia");
                return null;
            }
            else
            {
                Cliente clienteAtendido = head;
                head = head.Proximo;
                if (head == null)
                {
                    tail = null;
                }
                return clienteAtendido;
            }
        }

        public void MostrarFila()
        {
            if (FilaVazia())
            {
                Console.WriteLine("\nFila vazia");
            }
            else
            {

                Cliente aux = head;
                while (aux != null)
                {
                    Console.WriteLine();
                    Console.WriteLine("Nome: " + aux.Nome);
                    Console.WriteLine("Idade: " + aux.Idade);
                    Console.WriteLine("É prioritario? " + aux.EhPrioritario);
                    aux = aux.Proximo;
                }
            }
        }
    }
}
