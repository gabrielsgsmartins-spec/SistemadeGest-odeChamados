using SistemadeGestãodeChamados.Models;
using SistemadeGestãodeChamados.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemadeGestãodeChamados.Services
{
    public class ChamadoService
    {
        public void CriarChamado()
        {
            Console.WriteLine("Digite o titulo do chamado ");
            string titulo = Console.ReadLine();

            Console.WriteLine("Digite a descrição do chamado ");
            string descricao = Console.ReadLine();

            Console.WriteLine("Qual a prioridade do chamado:");
            Console.WriteLine("1 - Baixa");
            Console.WriteLine("2 - Média");
            Console.WriteLine("3 - Alta");
            Console.WriteLine("4 - Crítica");

            int opcao = int.Parse(Console.ReadLine());

            PrioridadeChamado prioridade;

            switch (opcao)
            {
                case 1:
                    prioridade = PrioridadeChamado.Baixa;
                    break;

                case 2:
                    prioridade = PrioridadeChamado.Media;
                    break;

                case 3:
                    prioridade = PrioridadeChamado.Alta;
                    break;

                case 4:
                    prioridade = PrioridadeChamado.Critica;
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    return;
            }
            StatusChamado status = StatusChamado.Aberto;

            // Criando o chamado
            Chamado chamado = new Chamado
            {

                Titulo = titulo,
                Descricao = descricao,
                Prioridade = prioridade,
                Status = status,
            };

            Console.WriteLine("Chamado criado com sucesso!");
            Console.WriteLine($"Id: {chamado.Id}");
            Console.WriteLine($"Título: {chamado.Titulo}");
            Console.WriteLine($"Descrição: {chamado.Descricao}");
            Console.WriteLine($"Prioridade: {chamado.Prioridade}");
            Console.WriteLine($"Status: {chamado.Status}");

            string linha = $" {chamado.Id};{chamado.Titulo};{chamado.Descricao};{chamado.Prioridade};{chamado.Status}";

            File.AppendAllText("Chamados.txt", linha + Environment.NewLine);

            Console.WriteLine("Chamado criado com sucesso!");
        }

        public void ListarChamados()
        {
            try
            {
                string[] linhas = File.ReadAllLines("Chamados.txt");

                foreach (string linha in linhas)
                {
                    Console.WriteLine(linha);
                }
             
               
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);


            }
        }
     


        public void BuscarChamadoPorId()
        {
            Console.Write("Digite o ID do chamado: ");
            int id = int.Parse(Console.ReadLine());

            string[] linhas = File.ReadAllLines("chamados.txt");

            foreach (string linha in linhas)
            {
                string[] dados = linha.Split('|');

                int idChamado = int.Parse(dados[0]);

                if (idChamado == id)
                {
                    Console.WriteLine("Chamado encontrado!");
                    Console.WriteLine($"ID: {dados[0]}");
                    Console.WriteLine($"Título: {dados[1]}");
                    Console.WriteLine($"Descrição: {dados[2]}");
                    Console.WriteLine($"Prioridade: {dados[3]}");
                    Console.WriteLine($"Status: {dados[4]}");

                    return;
                }
            }

            Console.WriteLine("Chamado não encontrado.");
        }





    }
}

