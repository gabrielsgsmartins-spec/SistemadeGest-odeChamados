using System;
using System.Collections.Generic;
using System.Text;

namespace SistemadeGestãodeChamados.Models.Enums
{
    public class Chamado
    {
        private static int proximoId = 1;
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public PrioridadeChamado Prioridade { get; set; }
        public StatusChamado Status { get; set; }

        public Chamado()
        {

        }

        public Chamado(int id, string titulo, string descricao,PrioridadeChamado prioridadeChamado, StatusChamado status)
        {
            Id = proximoId++;

            Titulo = titulo;
            Descricao = descricao;
            Prioridade = prioridadeChamado;
            Status = status;

        
        }
    }
}

