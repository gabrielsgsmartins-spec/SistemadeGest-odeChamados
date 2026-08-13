using SistemadeGestãodeChamados.Entities;
using SistemadeGestãodeChamados.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemadeGestãodeChamados.Services
{
    public class TecnicoService : Tecnico
    {
        public static void CriarTecnico()
        {
            try
            {


                Console.WriteLine("Digite o nome : ");
                string name = Console.ReadLine();
                Console.WriteLine("Digite o gmail : ");
                string gmail = Console.ReadLine();

                Console.WriteLine("Qual especialidade: ");
                string especialidade = Console.ReadLine();

                Tecnico tecnico = new Tecnico(name, gmail, especialidade);

                string linha = $"{tecnico.Name};{tecnico.Gmail};{tecnico.Especialidade}";

                File.AppendAllText("Pessoa.Tecnico.txt", linha + Environment.NewLine);

                Console.WriteLine("Técnico cadastrado com sucesso!");
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
        }
    }
}

