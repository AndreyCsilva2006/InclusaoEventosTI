using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json; // biblioteca da microsoft para lidar com texto para json
using System.Linq;
using InclusaoEventosTI.Models;

namespace InclusaoEventosTI.Services
{
    public class DataService
    {
        // caminho onde o arquivo JSON será salvo na pasta do projeto
        private readonly string _caminhoArquivo = "eventos_dados.json";

        // onde os dados ficam enquanto o programa roda (coleções genéricas)
        public List<Evento> Eventos { get; set; } = new List<Evento>();
        public List<Participante> Participantes { get; set; } = new List<Participante>();
        public List<Inscricao> Inscricoes { get; set; } = new List<Inscricao>();
        public List<Administrador> Administradores { get; set; } = new List<Administrador>();
        public List<Certificado> Certificados { get; set; } = new List<Certificado>();

        // método para salvar dados (usando LINQ e try e catch)
        public void SalvarDados()
        {
            try
            {
                // cria um objeto anônimo para empacotar tudo no JSON direto
                var dados = new { Eventos, Participantes, Inscricoes, Administradores, Certificados };
                string json = JsonSerializer.Serialize(dados, new JsonSerializerOptions { WriteIndented = true });

                // persistência de dados
                // grava/salva no arquivo físico do _caminhoArquivo = "eventos_dados.json"
                File.WriteAllText(_caminhoArquivo, json);
            }
            // as mensagens dos CATCHs vão pro console
            catch (IOException ex)
            {
                // caso o I/O (Input e Output) dê um erro, mostra mensagem abaixo 
                Console.WriteLine($"Erro de disco ao salvar: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                // mensagem de erro inesperado...
                Console.WriteLine($"Erro inesperado: {ex.Message}");
            }
        }

        // LINQ para filtrar os dados, como por exemplo esse que lista
        // os participantes que precisam de libras
        public List<Participante> ListarParticipantesQuePrecisamDeLibras()
        {
            // LINQ query where pra tabela Participantes para o atributo RequerInterpreteLibras
            // ajuda na gestão do evento (saber quantos intérpretes contratar).
            return Participantes.Where(p => p.RequerInterpreteLibras).ToList();
            
        }

        // método para Carregar Dados
        public void CarregarDados()
        {
            try
            {
                // tratamento de exceções (I/O) verifica se o arquivo existe antes de tentar abrir
                // ! = operador NOT, então tem que dar false para poder entrar no if
                if (!File.Exists(_caminhoArquivo))
                {
                    // return, pra evitar erro de arquivo não encontrado
                    return;
                }

                // lê todo o conteúdo do arquivo json e bota na variável json
                string json = File.ReadAllText(_caminhoArquivo);

                // 2. Configura as opções para não ter problema com letras maiúsculas/minúsculas
                var opcoes = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                // 3. Transforma o texto direto para o nosso Wrapper (sem usar dynamic)
                var wrapper = JsonSerializer.Deserialize<DadosWrapper>(json, opcoes);

                // 4. Se o wrapper não for nulo, alimenta as listas da classe
                if (wrapper != null)
                {
                    Eventos = wrapper.Eventos ?? new List<Evento>();
                    Participantes = wrapper.Participantes ?? new List<Participante>();
                    Inscricoes = wrapper.Inscricoes ?? new List<Inscricao>();
                    Administradores = wrapper.Administradores ?? new List<Administrador>();
                    Certificados = wrapper.Certificados ?? new List<Certificado>();
                }
            }
            catch (JsonException ex)
            {
                // erro se o arquivo json estiver corrompido ou mal formatado
                Console.WriteLine($"Erro na estrutura do arquivo de dados: {ex.Message}");
            }
            catch (IOException ex)
            {
                // erro falha de leitura (disco cheio ou outra coisa)
                Console.WriteLine($"Erro ao acessar o disco para leitura: {ex.Message}");
            }
        }

        // classe auxiliar para o json organizar as listas ao carregar
        private class DadosWrapper
        {
            public List<Evento> Eventos { get; set; }
            public List<Participante> Participantes { get; set; }
            public List<Inscricao> Inscricoes { get; set; }
            public List<Administrador> Administradores { get; set; } 
            public List<Certificado> Certificados { get; set; }       
        }

        // realizar inscricoes
        public string RealizarInscricao(int participanteId, int eventoId, int atividadeId)
        {
            try
            {
                // busca o participante e a atividade para validar se existem depois, usando LINQ
                var participante = Participantes.FirstOrDefault(p => p.Id == participanteId);
                var evento = Eventos.FirstOrDefault(e => e.Id == eventoId);

                // busca a atividade dentro da lista de atividades do evento
                var atividade = evento?.Atividades.FirstOrDefault(a => a.Id == atividadeId);

                // valida participante e atividade para ver se existem
                if (participante == null)
                    throw new Exception("Participante não encontrado no sistema.");

                if (atividade == null)
                    throw new Exception("Atividade não encontrada neste evento.");

                // se participante requer interprete de libras
                if (participante.RequerInterpreteLibras)
                {
                    // se o participante precisa de Libras, o sistema avisa no console
                    Console.WriteLine($"[LOG INCLUSÃO] Alerta: Participante {participante.Nome} requer intérprete para a atividade {atividade.Titulo}.");
                }

                // verificação de vaga
                int inscritosAtuais = Inscricoes.Count(i => i.AtividadeId == atividadeId);
                if (inscritosAtuais >= atividade.VagasTotais)
                {
                    throw new Exception("Desculpe, não há mais vagas para esta atividade.");
                }

                // criando objeto da inscricao
                var novaInscricao = new Inscricao
                {
                    Id = Inscricoes.Count + 1,
                    ParticipanteId = participanteId,
                    AtividadeId = atividadeId,
                    DataInscricao = DateTime.Now
                };

                Inscricoes.Add(novaInscricao);
                SalvarDados();

                return $"Inscrição realizada com sucesso para {participante.Nome}!";
            }
            catch (Exception ex)
            {
                return $"Erro ao processar inscrição: {ex.Message}";
            }
        }

        // gerar certificado
        public string GerarCertificado(int inscricaoId)
        {
            try
            {
                // busca a inscrição e verifica se ela já possui um certificado
                var inscricao = Inscricoes.FirstOrDefault(i => i.Id == inscricaoId);
                if (inscricao == null) throw new Exception("Inscrição não encontrada.");

                var certificadoExistente = Certificados.FirstOrDefault(c => c.InscricaoId == inscricaoId);
                if (certificadoExistente != null) throw new Exception("Certificado já emitido para esta inscrição.");

                // só gera se a presença estiver confirmada, caso contrário não vai gerar
                if (!inscricao.PresencaConfirmada) throw new Exception("Certificado indisponível: presença não confirmada.");

                // criando objeto do certificado
                var novoCertificado = new Certificado
                {
                    Id = Certificados.Count + 1,
                    InscricaoId = inscricaoId,
                    DataEmissao = DateTime.Now
                };

                // chamada do método que encapsula a lógica de gerar código único
                novoCertificado.GerarCodigo();

                Certificados.Add(novoCertificado);
                SalvarDados();

                return $"Certificado gerado com sucesso! Código: {novoCertificado.CodigoAutenticacao}";
            }
            catch (Exception ex)
            {
                return $"Erro ao emitir certificado: {ex.Message}";
            }
        }

        public void GarantirAdminPadrao()
        {
            CarregarDados();

            // verifica se o Admin "Master" já existe pelo cpf
            bool adminExiste = Administradores.Any(a => a.CPF == "123");

            if (!adminExiste)
            {
                // se não existe, cria o objeto
                var adminMaster = new Administrador
                {
                    Id = 1,
                    Nome = "Admin Andrey",
                    Email = "admin@ti.com",
                    CPF = "123",
                    Senha = "123",
                    NivelAcesso = "Master"
                };

                // adiciona na lista e salva no arquivo físico
                Administradores.Add(adminMaster);
                SalvarDados();
                Console.WriteLine("[SISTEMA] Admin padrão '123' criado com sucesso.");
            }
        }
    }
}