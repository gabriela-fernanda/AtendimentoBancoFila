using AtendimentoBancoFeitoEmSala;

Banco banco = new Banco();
int op;

void MostrarFila()
{
    Console.WriteLine("Fila prioritara: ");
    banco.FilaPrioritaria.MostrarFila();
    Console.WriteLine("Fila Normal");
    banco.FilaNormal.MostrarFila();
    Console.ReadLine();
}

do
{
    Console.WriteLine("1 - Adicionar");
    Console.WriteLine("2 - Atender");
    Console.WriteLine("3 - Mostrar Fila");
    Console.WriteLine("4 - Sair");
    op = int.Parse(Console.ReadLine());

    switch (op)
    {
        case 1:
            Console.WriteLine("Digite o nome do cliente: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite a idade do cliente: ");
            int idade = int.Parse(Console.ReadLine());

            Cliente c = new Cliente(nome, idade);

            if (c.EhPrioritario)
                banco.FilaPrioritaria.Enfileirar(c);
            else
                banco.FilaNormal.Enfileirar(c);
            MostrarFila();
            Console.Clear();
            break;
        case 2:
            c = banco.AtenderCliente();
            if (c is null)
                Console.WriteLine("Nenhum cliente na fila");
            else
                Console.WriteLine(c.ToString());
            MostrarFila();
            Console.Clear();
            break;
        case 3:
            MostrarFila();
            Console.Clear();
            break;
        default:
            break;

    }

} while (op != 4);