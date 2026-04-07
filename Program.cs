// executa testes
new InclusaoEventosTI.Tests.GerenciadorTeste().ExecutarFluxoCompleto();

// roda a aplicação
var builder = WebApplication.CreateBuilder(args); 

builder.Services.AddRazorPages();
builder.Services.AddSession();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    // Instancia o seu service e garante o admin
    var dataService = new InclusaoEventosTI.Services.DataService();
    dataService.GarantirAdminPadrao();
}

using (var scope = app.Services.CreateScope())
{
    var teste = new InclusaoEventosTI.Tests.GerenciadorTeste();
    teste.ExecutarFluxoCompleto();
}

app.UseSession();

app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();
// app.MapHub<HoraHub>("/horaHub");

app.Run();