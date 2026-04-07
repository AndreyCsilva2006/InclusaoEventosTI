using System;

namespace InclusaoEventosTI.Models
{
    public class Inscricao
    {
        public int Id { get; set; }
        public int ParticipanteId { get; set; } // ParticipanteID para facilitar na gravação do .json
        public int AtividadeId { get; set; }
        public DateTime DataInscricao { get; set; }
        public bool PresencaConfirmada { get; set; }

        
    }
}