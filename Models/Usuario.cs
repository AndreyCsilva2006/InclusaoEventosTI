namespace InclusaoEventosTI.Models
{
    // classe abstrata não pode ser instanciada sozinha apenas herdada,
    // e nesse caso vai ser herdada para Administrador e Participante
    public abstract class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string CPF { get; set; }
        public string Senha { get; set; } 

        // método valida senha 
        public void ValidarSenha(string senha)
        {
            // se vazio, falar "senha inválida"
            if (string.IsNullOrEmpty(senha)) throw new Exception("Senha inválida!");
        }
    }
}
