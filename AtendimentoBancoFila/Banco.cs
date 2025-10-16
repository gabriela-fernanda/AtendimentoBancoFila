using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendimentoBancoFila
{
    public class Banco
    {
        public Fila FilaNormal { get; set; }
        public Fila FilaPrioritaria { get; set; }

        public int Contador { get; set; }

        public Banco()
        {
            FilaNormal = new Fila();
            FilaPrioritaria = new Fila();
            Contador = 0;
        }

        public void AdicionarCliente(Cliente c)
        {
            if (c.EhPrioritario)
            {
                FilaPrioritaria.Enfileirar(c);
            }
            else
            {
                FilaNormal.Enfileirar(c);
            }
        }

        public void AtenderCliente() 
        {
            if(FilaPrioritaria.FilaVazia() && FilaNormal.FilaVazia())
            {
                Console.WriteLine("Ñao tem clientes na fila para atender");
            }
            else
            {
                if (FilaNormal.FilaVazia())
                {
                    Console.WriteLine("Atendendo fila prioritária: " + FilaPrioritaria.Desinfileirar().Nome);
                    Contador = 0;
                    return;
                }

                if (FilaPrioritaria.FilaVazia())
                {
                    Console.WriteLine("Atendendo fila normal: " + FilaNormal.Desinfileirar().Nome);
                    Contador++;
                    return;
                }

                if (Contador < 2)
                {
                    Console.WriteLine("Atendendo fila normal: " + FilaNormal.Desinfileirar().Nome);
                    Contador++;
                }
                else
                {
                    Console.WriteLine("Atendendo fila prioritária: " + FilaPrioritaria.Desinfileirar().Nome);
                    Contador = 0;
                }
            }

           
        }

        public void MostarFilas()
        {
            Console.WriteLine("\nFila normal: ");
            FilaNormal.MostrarFila();
            Console.WriteLine("\nFila prioritaria: ");
            FilaPrioritaria.MostrarFila();
        }
    }
}
