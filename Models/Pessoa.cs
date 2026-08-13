using System;
using System.Collections.Generic;
using System.Text;

namespace SistemadeGestãodeChamados.Entities
{
    public class Pessoa
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Gmail { get; set; }

        public Pessoa() 
        {

        }
        public Pessoa(string name, string gmail)
        {
            Id++;


            Name = name;
            Gmail = gmail;


        }



    }
}
