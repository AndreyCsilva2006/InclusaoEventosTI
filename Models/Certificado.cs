namespace InclusaoEventosTI.Models
{
    public class Certificado
    {
        public int Id { get; set; }
        public int InscricaoId { get; set; } // liga o certificado a uma inscrição específica
        public DateTime DataEmissao { get; set; }
        public string CodigoAutenticacao { get; set; } // para validar o documento

        // método para gerar um código único para validar o certificado
        // melhor assim porque é só chamar o método
        public void GerarCodigo()
        {
            // exemplo simples de lógica que gera um código único
            CodigoAutenticacao = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        }
    }
}
