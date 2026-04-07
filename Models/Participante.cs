namespace InclusaoEventosTI.Models
{
    public class Participante : Usuario
    {
        // Requisito de Acessibilidade
        public bool RequerInterpreteLibras { get; set; }
        public string Instituicao { get; set; }
    }
}
