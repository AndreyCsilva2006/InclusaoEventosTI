namespace InclusaoEventosTI.Models
{
    public class Atividade
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Horario { get; set; } // O horário em String apenas para mostrar, aqui pode ser um DateTime
        public int VagasTotais { get; set; }
        // link para a tradução em libras
        public string LinkVideoLibras { get; set; }
    }
}
