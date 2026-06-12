using System;
using Estacionamento.Models;
using Estacionamento.Repositories;
using Estacionamento.Enums;
using Estacionamento.Data;
using System.Data.SqlClient;

namespace Estacionamento
{
    class Program
    {
        private static VeiculoRepository veiculoRepo = new VeiculoRepository();
        private static TicketRepository ticketRepo = new TicketRepository();

        static void Main(string[] args)
        {
            // Tenta testar conexao com o banco
            Console.WriteLine("Testando conexao com o banco de dados SQL Server...");
            try
            {
                using (SqlConnection conn = Conexao.ObterConexao())
                {
                    conn.Open();
                }
                Console.WriteLine("Conexao com o SQL Server estabelecida com sucesso!");
                System.Threading.Thread.Sleep(1000);
            }
            catch (Exception)
            {
                Conexao.UsarSimulacao = true;
                Console.WriteLine("\nAVISO: Nao foi possivel conectar ao SQL Server local.");
                Console.WriteLine("O sistema rodara no MODO SIMULACAO (dados armazenados na memoria).");
                Console.WriteLine("Pressione qualquer tecla para abrir o menu do sistema...");
                LerTecla();
            }

            bool rodando = true;

            while (rodando)
            {
                LimparConsole();
                Console.WriteLine("========================================");
                Console.WriteLine("     SISTEMA DE ESTACIONAMENTO C#       ");
                if (Conexao.UsarSimulacao)
                {
                    Console.WriteLine("       [ MODO SIMULACAO - MEMORIA ]     ");
                }
                else
                {
                    Console.WriteLine("       [ CONECTADO AO SQL SERVER ]      ");
                }
                Console.WriteLine("========================================");
                Console.WriteLine("1 - Cadastrar Veiculo");
                Console.WriteLine("2 - Registrar Entrada (Gerar Ticket)");
                Console.WriteLine("3 - Registrar Saida (Calcular Valor)");
                Console.WriteLine("4 - Efetuar Pagamento");
                Console.WriteLine("0 - Sair");
                Console.WriteLine("========================================");
                Console.Write("Escolha uma opcao: ");

                string opcao = Console.ReadLine();
                if (opcao == null)
                {
                    rodando = false;
                    break;
                }
                try
                {
                    switch (opcao)
                    {
                        case "1":
                            CadastrarVeiculo();
                            break;
                        case "2":
                            RegistrarEntrada();
                            break;
                        case "3":
                            RegistrarSaida();
                            break;
                        case "4":
                            EfetuarPagamento();
                            break;
                        case "0":
                            rodando = false;
                            Console.WriteLine("Saindo do sistema...");
                            break;
                        default:
                            Console.WriteLine("Opcao invalida! Pressione qualquer tecla para continuar.");
                            LerTecla();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(string.Format("\nOcorreu um erro: {0}", ex.Message));
                    Console.ResetColor();
                    Console.WriteLine("Pressione qualquer tecla para voltar ao menu.");
                    LerTecla();
                }
            }
        }

        static void CadastrarVeiculo()
        {
            LimparConsole();
            Console.WriteLine("--- CADASTRAR VEICULO ---");

            Console.Write("Digite a placa do veiculo: ");
            string placa = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(placa))
            {
                Console.WriteLine("A placa nao pode ser vazia.");
                LerTecla();
                return;
            }

            Veiculo veiculoExistente = veiculoRepo.ObterPorPlaca(placa);
            if (veiculoExistente != null)
            {
                Console.WriteLine(string.Format("Veiculo com placa {0} ja cadastrado ({1}).", placa, veiculoExistente.Modelo));
                LerTecla();
                return;
            }

            Console.Write("Digite o modelo: ");
            string modelo = Console.ReadLine() ?? "";

            Console.Write("Digite a cor: ");
            string cor = Console.ReadLine() ?? "";

            Console.WriteLine("Escolha o tipo do veiculo:");
            Console.WriteLine("1 - Carro");
            Console.WriteLine("2 - Moto");
            Console.WriteLine("3 - Caminhao");
            Console.Write("Opcao: ");
            string tipoEscolha = Console.ReadLine() ?? "";

            Veiculo novoVeiculo;
            if (tipoEscolha == "1")
            {
                novoVeiculo = new Carro();
            }
            else if (tipoEscolha == "2")
            {
                novoVeiculo = new Moto();
            }
            else if (tipoEscolha == "3")
            {
                novoVeiculo = new Caminhao();
            }
            else
            {
                Console.WriteLine("Tipo invalido! Cadastro cancelado.");
                LerTecla();
                return;
            }

            novoVeiculo.Placa = placa;
            novoVeiculo.Modelo = modelo;
            novoVeiculo.Cor = cor;

            veiculoRepo.Cadastrar(novoVeiculo);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nVeiculo cadastrado com sucesso!");
            Console.ResetColor();
            Console.WriteLine("Pressione qualquer tecla para continuar.");
            LerTecla();
        }

        static void RegistrarEntrada()
        {
            LimparConsole();
            Console.WriteLine("--- ENTRADA DE VEICULO (GERAR TICKET) ---");

            Console.Write("Digite a placa do veiculo: ");
            string placa = Console.ReadLine() ?? "";

            Veiculo veiculo = veiculoRepo.ObterPorPlaca(placa);
            if (veiculo == null)
            {
                Console.WriteLine("Veiculo nao encontrado! Cadastre o veiculo primeiro.");
                LerTecla();
                return;
            }

            Ticket ticketAberto = ticketRepo.ObterTicketAbertoPorPlaca(placa);
            if (ticketAberto != null)
            {
                Console.WriteLine(string.Format("Este veiculo ja esta no estacionamento (Vaga: {0}).", ticketAberto.Vaga));
                LerTecla();
                return;
            }

            Console.Write("Digite a vaga a ser ocupada (ex: A10): ");
            string vaga = Console.ReadLine() ?? "";

            Ticket novoTicket = new Ticket();
            novoTicket.PlacaVeiculo = placa;
            novoTicket.DataEntrada = DateTime.Now;
            novoTicket.Vaga = vaga;
            novoTicket.Status = "Aberto";

            Console.Write("Deseja simular que o veiculo entrou no passado para testar? (s/n): ");
            string simular = Console.ReadLine() ?? "";
            if (simular.ToLower() == "s")
            {
                Console.Write("Quantos minutos no passado o veiculo entrou?: ");
                int minutos;
                if (int.TryParse(Console.ReadLine(), out minutos))
                {
                    novoTicket.DataEntrada = DateTime.Now.AddMinutes(-minutos);
                    Console.WriteLine(string.Format("Horario de entrada simulado para: {0}", novoTicket.DataEntrada));
                }
            }

            ticketRepo.CriarTicket(novoTicket);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nTicket gerado com sucesso! Entrada liberada.");
            Console.ResetColor();
            Console.WriteLine(string.Format("Horario: {0}", novoTicket.DataEntrada));
            Console.WriteLine("Pressione qualquer tecla para continuar.");
            LerTecla();
        }

        static void RegistrarSaida()
        {
            LimparConsole();
            Console.WriteLine("--- REGISTRAR SAIDA ---");

            Console.Write("Digite a placa do veiculo: ");
            string placa = Console.ReadLine() ?? "";

            Ticket ticket = ticketRepo.ObterTicketAbertoPorPlaca(placa);
            if (ticket == null)
            {
                Console.WriteLine("Nenhum ticket em aberto encontrado para esta placa.");
                LerTecla();
                return;
            }

            DateTime dataSaida = DateTime.Now;
            double totalMinutos = (dataSaida - ticket.DataEntrada).TotalMinutes;

            Console.WriteLine(string.Format("\nEntrada: {0}", ticket.DataEntrada));
            Console.WriteLine(string.Format("Saida: {0}", dataSaida));
            Console.WriteLine(string.Format("Tempo total: {0:F1} minutos", totalMinutos));

            decimal valorTotal = 0;

            if (totalMinutos <= 15)
            {
                Console.WriteLine("Permanencia de ate 15 minutos. Isento de pagamento!");
                valorTotal = 0;
            }
            else
            {
                int horas = (int)(totalMinutos / 60);
                double minutosRestantes = totalMinutos % 60;

                if (minutosRestantes > 30)
                {
                    horas++;
                }
                else if (horas == 0 && minutosRestantes > 15)
                {
                    horas = 1;
                }

                if (ticket.Veiculo != null)
                {
                    valorTotal = ticket.Veiculo.CalcularValor(horas);
                    Console.WriteLine(string.Format("Valor calculado para {0} ({1} hora(s) cobrada(s)): R$ {2:F2}", ticket.Veiculo.GetType().Name, horas, valorTotal));
                }
                else
                {
                    Console.WriteLine("Erro: Veiculo nao carregado corretamente.");
                    LerTecla();
                    return;
                }
            }

            ticketRepo.RegistrarSaida(ticket.Id, dataSaida, valorTotal);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nSaida registrada no ticket!");
            Console.ResetColor();
            Console.WriteLine("Va para a opcao 4 do menu para pagar e finalizar.");
            Console.WriteLine("Pressione qualquer tecla para continuar.");
            LerTecla();
        }

        static void EfetuarPagamento()
        {
            LimparConsole();
            Console.WriteLine("--- PAGAMENTO DE TICKET ---");

            Console.Write("Digite a placa do veiculo: ");
            string placa = Console.ReadLine() ?? "";

            Ticket ticket = ticketRepo.ObterTicketAbertoPorPlaca(placa);
            if (ticket == null)
            {
                Console.WriteLine("Nenhum ticket aberto encontrado. Talvez a saida nao foi registrada ou ja foi pago.");
                LerTecla();
                return;
            }

            if (ticket.ValorTotal == null || ticket.DataSaida == null)
            {
                Console.WriteLine("Voce precisa registrar a SAIDA (opcao 3) antes de realizar o pagamento.");
                LerTecla();
                return;
            }

            decimal valorCobrado = ticket.ValorTotal.Value;
            Console.WriteLine(string.Format("\nValor total a pagar: R$ {0:F2}", valorCobrado));

            if (valorCobrado == 0)
            {
                Console.Write("Valor zerado (isento). Confirmar liberacao? (s/n): ");
                string resp = Console.ReadLine() ?? "";
                if (resp.ToLower() != "s")
                {
                    Console.WriteLine("Pagamento cancelado.");
                    LerTecla();
                    return;
                }

                Pagamento pagZero = new Pagamento();
                pagZero.TicketId = ticket.Id;
                pagZero.Tipo = TipoPagamento.Dinheiro;
                pagZero.ValorPago = 0;
                pagZero.DataPagamento = DateTime.Now;

                ticketRepo.PagarTicket(pagZero);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Ticket fechado com sucesso (Isento)!");
                Console.ResetColor();
                LerTecla();
                return;
            }

            Console.WriteLine("Escolha a forma de pagamento:");
            Console.WriteLine("1 - Dinheiro");
            Console.WriteLine("2 - Cartao");
            Console.Write("Opcao: ");
            string tipoPagChoice = Console.ReadLine() ?? "";

            TipoPagamento tipoPag;
            decimal valorRecebido = 0;

            if (tipoPagChoice == "1")
            {
                tipoPag = TipoPagamento.Dinheiro;
                Console.Write("Digite o valor em dinheiro entregue pelo cliente: ");
                if (!decimal.TryParse(Console.ReadLine(), out valorRecebido))
                {
                    Console.WriteLine("Valor invalido! Pagamento cancelado.");
                    LerTecla();
                    return;
                }

                if (valorRecebido < valorCobrado)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Valor pago e insuficiente! Pagamento nao realizado.");
                    Console.ResetColor();
                    LerTecla();
                    return;
                }

                decimal troco = valorRecebido - valorCobrado;
                if (troco > 0)
                {
                    Console.WriteLine(string.Format("Troco a devolver: R$ {0:F2}", troco));
                }
            }
            else if (tipoPagChoice == "2")
            {
                tipoPag = TipoPagamento.Cartao;
                valorRecebido = valorCobrado;
                Console.WriteLine("Transacao aprovada na maquininha!");
            }
            else
            {
                Console.WriteLine("Opcao invalida. Pagamento cancelado.");
                LerTecla();
                return;
            }

            Pagamento novoPagamento = new Pagamento();
            novoPagamento.TicketId = ticket.Id;
            novoPagamento.Tipo = tipoPag;
            novoPagamento.ValorPago = valorCobrado;
            novoPagamento.DataPagamento = DateTime.Now;

            ticketRepo.PagarTicket(novoPagamento);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nPagamento registrado e ticket finalizado com sucesso!");
            Console.ResetColor();
            Console.WriteLine("Pressione qualquer tecla para continuar.");
        }

        static void LerTecla()
        {
            try
            {
                if (Console.IsInputRedirected)
                {
                    Console.ReadLine();
                }
                else
                {
                    Console.ReadKey();
                }
            }
            catch (Exception)
            {
                Console.ReadLine();
            }
        }

        static void LimparConsole()
        {
            try
            {
                Console.Clear();
            }
            catch (Exception)
            {
                Console.WriteLine("\n----------------------------------------\n");
            }
        }
    }
}
