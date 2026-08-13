using SistemadeGestãodeChamados.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemadeGestãodeChamados.Services
{
    public class UsuarioService
    {
        public void CadastrarUsuario()
        {
            try
            {


                Console.WriteLine("Digite o nome : ");
                string name = Console.ReadLine();
                Console.WriteLine("Digite o gmail : ");
                string gmail = Console.ReadLine();

                Console.WriteLine("Qual Setor: ");
                string setor = Console.ReadLine();

                Usuario usuario = new Usuario(name, gmail, setor);

                string linha = $"{usuario.Name};{usuario.Gmail};{usuario.Setor}";

                File.AppendAllText("Pessoa.Usuario.txt", linha + Environment.NewLine);

                Console.WriteLine("usuário cadastrado com sucesso!");
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);

            }
        }
    }
}
