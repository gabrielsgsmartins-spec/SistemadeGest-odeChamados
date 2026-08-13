using SistemadeGestãodeChamados.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemadeGestãodeChamados.Models
{
    public class Usuario : Pessoa
    {
        public string Setor { get; set; }

        public Usuario()
        {

        }

        public Usuario(string gmail, string name, string setor): base (gmail, name)
        {
            Setor = setor; 
        }
    }
}
