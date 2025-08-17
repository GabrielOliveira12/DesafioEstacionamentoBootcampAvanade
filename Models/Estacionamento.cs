using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace DesafioEstacionamentoAvanade.Models
{
    public class Estacionamento
    {
        private decimal ValorHora = 0;
        private decimal ValorInicial = 0;
        private int Vagas = 10;
        private List<string> Veiculos = new List<string>();

        public Estacionamento(decimal ValorHora, decimal ValorInicial)
        {
            this.ValorHora = ValorHora;
            this.ValorInicial = ValorInicial;
        }

        public void AdicionarVeiculo()
        {
            if (Vagas == 0)
            {
                Console.WriteLine("Não é possível guardar o seu veículo, o estacionamento está lotado!");
                return;
            }

            Console.WriteLine("Digite a placa do veículo para estacionar:");
            string? placa = Console.ReadLine()?.ToUpper();

            if (Veiculos.Contains(placa))
            {
                Console.WriteLine("Este veículo ja está estacionado!");
                return;
            }

            Veiculos.Add(placa);
            Vagas--;
            Console.WriteLine($"Veículo \"{placa}\" adicionado com sucesso.");
        }

        public void RemoverVeiculo()
        {
            if (!Veiculos.Any())
            {
                Console.WriteLine("Não é possível removar nenhum veículo, pois não há nenhum veículo estacionado!");
                return;
            }

            Console.WriteLine("Os veículos estacionados são:");

            for (int i = 0; i < Veiculos.Count; i++)
            {
                Console.WriteLine($"{i + 1}- {Veiculos[i]}");
            }

            Console.WriteLine("Selecione o veículo que deseja remover pelo número:");
            string? opcaoString = Console.ReadLine();

            if (!int.TryParse(opcaoString, out int opcao) || opcao <= 0 || opcao > Veiculos.Count)
            {
                Console.WriteLine("Opção inválida. Por favor, digite um número da lista.");
                return;
            }

            string placaRemover = Veiculos[opcao - 1];
            Veiculos.Remove(placaRemover);

            Console.WriteLine("Digite quantas horas seu veículo ficou estacionado");
            string? horasString = Console.ReadLine();
            decimal horas = 0;

            if (!decimal.TryParse(horasString, out horas))
            {
                Console.WriteLine("Valor de horas inválido. Tente novamente.");
                return;
            }

            decimal valorFinal = ValorInicial + (ValorHora * horas);
            Console.WriteLine($"O veículo com a placa \"{placaRemover}\" foi removido. O valor total ficou R${valorFinal}");
            Vagas++;
        }

        public void ListarVeiculos()
        {

            if (!Veiculos.Any())
            {
                Console.WriteLine("Não há veículos estacionados.");
                return;
            }
            
            Console.WriteLine("Os veículos estacionados são:");
            foreach (string placa in Veiculos)
            {
                Console.WriteLine($"- {placa}");
            }
        }

        public void MostrarVagasDisponiveis()
        {
            if (Vagas == 0)
            {
                Console.WriteLine($"Não possui vagas disponiveis");
                return;
            }

            Console.WriteLine($"Existem {Vagas} disponíveis");
        }
    }
}