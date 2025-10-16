using AtendimentoBancoFila;

Banco banco = new Banco();
int opcao;

do
{
    Console.WriteLine("\nEscolha uma opção: \n[1] Adicionar Cliente \n[2]Atender Proximo Cliente \n[3] Mostrar Filas \n[0] Sair");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Cliente cliente = new Cliente();
            Console.WriteLine("Digite o nome do cliente: ");
            cliente.Nome = Console.ReadLine();

            Console.WriteLine("Digite a idade do cliente: ");
            cliente.Idade = int.Parse(Console.ReadLine());

            Console.WriteLine("O cliente é prioritario?: (1 - Sim ou 2 - Não)");
            int resposta = int.Parse(Console.ReadLine());

            if (resposta == 1)
            {
                cliente.EhPrioritario = true;
            }
            else if (resposta == 2)
            {
                cliente.EhPrioritario = false;
            }
            else
            {
                Console.WriteLine("Entrada inválida. Digite apenas 1 para sim ou 2 para não.");
            }
            banco.AdicionarCliente(cliente);
            break;
        case 2:
            banco.AtenderCliente();
            break;
        case 3:
            banco.MostarFilas();
            break;
        case 0:
            Console.WriteLine("Tchau tchau");
            break;
        default:
            Console.WriteLine("Opção invallida");
            break;


    }

} while (opcao != 0);


