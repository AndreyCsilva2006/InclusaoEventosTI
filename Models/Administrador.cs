namespace InclusaoEventosTI.Models
{
    
    public class Administrador : Usuario // herança da classe Usuario
    {
        // nível de permissão para o admin poder criar os eventos, validar certificados e etc...
        public string NivelAcesso { get; set; }

    }
}
