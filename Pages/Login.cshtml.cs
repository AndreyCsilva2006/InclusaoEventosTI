using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using InclusaoEventosTI.Services;
using System.Linq;

namespace InclusaoEventosTI.Pages
{
    public class LoginModel : PageModel
    {
        private readonly DataService _service = new DataService();

        [BindProperty]
        public string CpfLogin { get; set; }
        [BindProperty]
        public string SenhaLogin { get; set; }

        public IActionResult OnPost()
        {
            _service.CarregarDados();

            // tenta achar como participante
            var participante = _service.Participantes
                .FirstOrDefault(p => p.CPF == CpfLogin && p.Senha == SenhaLogin);

            // salvando sessão
            if (participante != null)
            {
                HttpContext.Session.SetString("UsuarioNome", participante.Nome);
                HttpContext.Session.SetString("UsuarioEmail", participante.Email);
                HttpContext.Session.SetString("UsuarioCPF", participante.CPF);
                HttpContext.Session.SetString("UsuarioTipo", "Participante");
                return RedirectToPage("Index");
            }

            // se não achou, tenta achar como admin
            var admin = _service.Administradores
                .FirstOrDefault(p => p.CPF == CpfLogin && p.Senha == SenhaLogin);

            // salva sessão com admin
            if (admin != null)
            {
                HttpContext.Session.SetString("UsuarioNome", admin.Nome);
                HttpContext.Session.SetString("UsuarioTipo", "Admin");
                HttpContext.Session.SetString("NivelAcesso", admin.NivelAcesso);
                return RedirectToPage("Index"); // Ou uma página "AdminPanel" se preferir
            }

            TempData["Erro"] = "CPF ou Senha incorretos!";
            return Page();

            //var usuario = _service.Participantes
            //    .FirstOrDefault(p => p.CPF == CpfLogin && p.Senha == SenhaLogin);

            //if (usuario != null)
            //{
            //    // salva o nome na sessão (pra poder mostrar os dados na página home/index)
            //    HttpContext.Session.SetString("UsuarioNome", usuario.Nome);
            //    HttpContext.Session.SetString("UsuarioEmail", usuario.Email);
            //    HttpContext.Session.SetString("UsuarioCPF", usuario.CPF);
            //    return RedirectToPage("Index");
            //}

            //TempData["Erro"] = "CPF ou Senha incorretos!";
            //return Page();
        }
    }
}