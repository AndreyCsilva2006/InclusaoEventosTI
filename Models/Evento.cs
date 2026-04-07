using System;
using System.Collections.Generic;

namespace InclusaoEventosTI.Models
{
    public class Evento
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public DateTime DataInicio { get; set; }

        // coleção genérica
        public List<Atividade> Atividades { get; set; } = new List<Atividade>();

        // método adicionar atividade
        public void AdicionarAtividade(Atividade atividade)
        {
            // verificação se atividade ´´e nula
            if (atividade == null) throw new ArgumentNullException("Atividade não pode ser nula.");
            Atividades.Add(atividade);
        }
    }
}
