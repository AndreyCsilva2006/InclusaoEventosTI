using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using InclusaoEventosTI.Models;
using InclusaoEventosTI.Services;

namespace InclusaoEventosTI.Pages
{
    public class IndexModel : PageModel
    {
        private readonly DataService _dataService;

        [BindProperty]
        public string NomeParticipante { get; set; }

        [BindProperty]
        public string EmailParticipante { get; set; }

        [BindProperty]
        public string CPF { get; set; }

        [BindProperty]
        public string SenhaParticipante { get; set; }

        [BindProperty]
        public string Instituicao { get; set; }

        [BindProperty]
        public bool RequerLibras { get; set; }

        public IndexModel()
        {
            _dataService = new DataService();
            _dataService.CarregarDados();
        }

        public List<Atividade> ListaAtividades { get; set; }

        // nome que irá aparecer quando logado e as outras informações
        public string NomeLogado { get; set; }
        public string EmailLogado { get; set; }
        public string UsuarioTipo { get; set; }
        public string CpfLogado { get; set; }

        public void OnGet()
        {
            _dataService.CarregarDados();

            NomeLogado = HttpContext.Session.GetString("UsuarioNome");
            UsuarioTipo = HttpContext.Session.GetString("UsuarioTipo"); 
            EmailLogado = HttpContext.Session.GetString("UsuarioEmail");
            CpfLogado = HttpContext.Session.GetString("UsuarioCPF");

            // se não tiver nenhum, cria um padrão pra poder testar
            if (_dataService.Eventos.Count == 0 || _dataService.Eventos[0].Atividades.Count < 4)
            {
                _dataService.Eventos.Clear(); // limpa para não duplicar
                var ev1 = new Evento { Id = 1, Titulo = "Evento Tech 2026", DataInicio = DateTime.Now };

                ev1.AdicionarAtividade(new Atividade { Id = 1, Titulo = "HTML e CSS Modernos", Horario = "09:00 - 11:00", Descricao = "Fundamentos da web.", VagasTotais = 50, LinkVideoLibras = "link" });
                ev1.AdicionarAtividade(new Atividade { Id = 2, Titulo = "JavaScript Avançado", Horario = "11:30 - 13:00", Descricao = "Lógica e funções.", VagasTotais = 40, LinkVideoLibras = "link" });
                ev1.AdicionarAtividade(new Atividade { Id = 3, Titulo = "Acessibilidade Web", Horario = "14:00 - 16:00", Descricao = "Inclusão com Libras.", VagasTotais = 100, LinkVideoLibras = "link" });

                // atividade SEM LIBRAS para teste
                ev1.AdicionarAtividade(new Atividade { Id = 4, Titulo = "Web Responsiva", Horario = "16:30 - 18:00", Descricao = "Layouts para mobile.", VagasTotais = 30, LinkVideoLibras = null });

                _dataService.Eventos.Add(ev1);
                _dataService.SalvarDados();
            }

            ListaAtividades = _dataService.Eventos.FirstOrDefault()?.Atividades ?? new List<Atividade>();
        }

        public IActionResult OnPost()
        {
            if (!string.IsNullOrEmpty(NomeParticipante))
            {
                // carrega os dados do banco de dados pra poder verificar se o email ou o cpf
                // já foram cadastrados antes
                _dataService.CarregarDados();

                bool jaExisteCpf = _dataService.Participantes.Any(p => p.CPF == this.CPF);
                bool jaExisteEmail = _dataService.Participantes.Any(p => p.Email == this.EmailParticipante);

                if (jaExisteCpf)
                {
                    TempData["ErroCadastro"] = "Este CPF já está cadastrado no evento!";
                    return Page();
                }

                if (jaExisteEmail)
                {
                    TempData["ErroCadastro"] = "Este E-mail já está sendo utilizado!";
                    return Page();
                }

                var novoParticipante = new Participante
                {
                    Id = _dataService.Participantes.Count + 1,
                    Nome = NomeParticipante,
                    Email = EmailParticipante,
                    CPF = this.CPF,
                    Senha = this.SenhaParticipante,
                    Instituicao = this.Instituicao,
                    RequerInterpreteLibras = this.RequerLibras
                };

                _dataService.Participantes.Add(novoParticipante);
                _dataService.SalvarDados();

                TempData["Mensagem"] = $"Inscrição de {NomeParticipante} realizada com sucesso!";
                return RedirectToPage("Login");
            }

            return Page();
        }
    }
}