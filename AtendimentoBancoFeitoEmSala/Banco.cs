using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AtendimentoBancoFeitoEmSala
{
    public class Banco
    {
        public Fila FilaNormal { get; set; }
        public Fila FilaPrioritaria { get; set; }

        public int Contador { get; set; }

        public Banco()
        {
            this.FilaNormal = new Fila();
            this.FilaPrioritaria = new Fila();
            this.Contador = 0;
        }

        public Cliente AtenderCliente()
        {
            if(this.FilaNormal.Vazia() && this.FilaPrioritaria.Vazia())
            {
                return null;
            }
            else
            {
                if (this.FilaPrioritaria.Vazia())
                {
                    return FilaNormal.Desenfilerar();
                }else if (this.FilaNormal.Vazia())
                {
                    return FilaPrioritaria.Desenfilerar();
                }
                else
                {
                    if(Contador % 3 == 0)
                    {
                        this.Contador++;
                        return FilaPrioritaria.Desenfilerar();

                    }
                    else
                    {
                        this.Contador++;
                        return FilaNormal.Desenfilerar();
                    }
                }
            }
        }
    }
}
