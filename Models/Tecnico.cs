using SistemadeGestãodeChamados.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemadeGestãodeChamados.Models
{
    public class Tecnico : Pessoa
    {
        public string Especialidade { get; set; }

        public Tecnico()

        {

        }
        public Tecnico(string name, string gmail, string especialidade): base(name, gmail)
        {
            Especialidade = especialidade;

        }
    }
}
