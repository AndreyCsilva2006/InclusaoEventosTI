using InclusaoEventosTI.Models;
using InclusaoEventosTI.Services;
using System;
using System.Diagnostics;
using System.Linq;

namespace InclusaoEventosTI.Tests
{
    public class GerenciadorTeste
    {
        private readonly DataService _service;

        public GerenciadorTeste()
        {
            _service = new DataService();
            // tenta carregar dados existentes logo ao iniciar o teste
            _service.CarregarDados();
        }

        public void ExecutarFluxoCompleto()
        {
            Stopwatch cronometro = Stopwatch.StartNew();
            try
            {
                Console.WriteLine("--- INICIANDO TESTE DE SISTEMA INCLUSIVO ---");

                // criar um Participante que precisa de Libras
                var p1 = new Participante
                {
                    Id = 1,
                    Nome = "Participante Teste",
                    Email = "participa@gmail.com",
                    CPF = "123.456.789-00",
                    RequerInterpreteLibras = true,
                    Instituicao = "UNIP"
                };
                _service.Participantes.Add(p1);

                // criar um Evento e uma Atividade
                var eventoTI = new Evento { Id = 1, Titulo = "Semana de Tecnologia 2026", DataInicio = DateTime.Now };
                var palestra = new Atividade
                {
                    Id = 101,
                    Titulo = "Desenvolvimento C# para Todos",
                    VagasTotais = 2,
                    LinkVideoLibras = "http://video.libras/aula1"
                };
                eventoTI.AdicionarAtividade(palestra);
                _service.Eventos.Add(eventoTI);

                // testar o RealizarInscriaoo
                Console.WriteLine(_service.RealizarInscricao(p1.Id, eventoTI.Id, palestra.Id));

                // simular presença e gerar certificado
                var inscricao = _service.Inscricoes.First();
                inscricao.PresencaConfirmada = true;
                Console.WriteLine(_service.GerarCertificado(inscricao.Id));

                // salvando os testes
                _service.SalvarDados();

                // parou o cronometro aqui
                cronometro.Stop();

                Console.WriteLine("--- TESTE FINALIZADO: Verifique o arquivo eventos_dados.json ---");
                Console.WriteLine($"TEMPO TOTAL DE EXECUÇÃO: {cronometro.Elapsed.TotalMilliseconds} ms");
            }
            catch (Exception ex)
            {
                // para o cronometro aqui caso o teste dê erro
                if (cronometro.IsRunning) cronometro.Stop();

                Console.WriteLine($"FALHA NO TESTE: {ex.Message}");
            }
        }
    }
}