using DesafioEstacionamentoAvanade.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;

decimal valorHora = 5;
decimal valorInicial = 10;

Estacionamento es = new Estacionamento(valorHora, valorInicial);


string opcao = string.Empty;
bool exibirMenu = true;

while (exibirMenu)
{
    Console.Clear();
    Console.WriteLine("Digite a sua opção:");
    Console.WriteLine("1 - Mostrar quantidade de vagas");
    Console.WriteLine("2 - Cadastrar veículo");
    Console.WriteLine("3 - Remover veículo");
    Console.WriteLine("4 - Listar veículos");
    Console.WriteLine("5 - Encerrar");

    switch (Console.ReadLine())
    {
        case "1":
            es.MostrarVagasDisponiveis();
            break;

        case "2":
            es.AdicionarVeiculo();
            break;

        case "3":
            es.RemoverVeiculo();
            break;

        case "4":
            es.ListarVeiculos();
            break;

        case "5":
            exibirMenu = false;
            break;

        default:
            Console.WriteLine("Opção inválida, favor tentar novamente");
            break;
    }

    Console.WriteLine("Pressione uma tecla para continuar");
    Console.ReadLine();
}

Console.WriteLine("O programa se encerrou");

