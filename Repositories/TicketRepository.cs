using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Estacionamento.Data;
using Estacionamento.Models;
using Estacionamento.Enums;

namespace Estacionamento.Repositories
{
    public class TicketRepository
    {
        private VeiculoRepository veiculoRepo = new VeiculoRepository();

        // Listas para simulacao em memoria
        private static List<Ticket> ticketsSimulados = new List<Ticket>();
        private static List<Pagamento> pagamentosSimulados = new List<Pagamento>();
        private static int proximoIdTicket = 1;
        private static int proximoIdPagamento = 1;

        // Cria um ticket de entrada no banco de dados (ou memoria)
        public void CriarTicket(Ticket ticket)
        {
            if (Conexao.UsarSimulacao)
            {
                ticket.Id = proximoIdTicket++;
                ticket.Veiculo = veiculoRepo.ObterPorPlaca(ticket.PlacaVeiculo);
                ticketsSimulados.Add(ticket);
                return;
            }

            using (SqlConnection conn = Conexao.ObterConexao())
            {
                string sql = "INSERT INTO Tickets (PlacaVeiculo, DataEntrada, Vaga, Status) VALUES (@Placa, @DataEntrada, @Vaga, @Status)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Placa", ticket.PlacaVeiculo);
                    cmd.Parameters.AddWithValue("@DataEntrada", ticket.DataEntrada);
                    cmd.Parameters.AddWithValue("@Vaga", ticket.Vaga);
                    cmd.Parameters.AddWithValue("@Status", ticket.Status);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Busca o ticket que ainda esta com status 'Aberto' para o veiculo (ou memoria)
        public Ticket ObterTicketAbertoPorPlaca(string placa)
        {
            if (Conexao.UsarSimulacao)
            {
                foreach (var t in ticketsSimulados)
                {
                    if (t.PlacaVeiculo.Equals(placa, StringComparison.OrdinalIgnoreCase) && t.Status == "Aberto")
                    {
                        return t;
                    }
                }
                return null;
            }

            using (SqlConnection conn = Conexao.ObterConexao())
            {
                string sql = "SELECT Id, PlacaVeiculo, DataEntrada, DataSaida, Vaga, ValorTotal, Status FROM Tickets WHERE PlacaVeiculo = @Placa AND Status = 'Aberto'";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Placa", placa);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Ticket ticket = new Ticket();
                            ticket.Id = reader.GetInt32(0);
                            ticket.PlacaVeiculo = reader.GetString(1);
                            ticket.DataEntrada = reader.GetDateTime(2);
                            ticket.DataSaida = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3);
                            ticket.Vaga = reader.GetString(4);
                            ticket.ValorTotal = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5);
                            ticket.Status = reader.GetString(6);

                            // Carrega o veiculo associado
                            ticket.Veiculo = veiculoRepo.ObterPorPlaca(ticket.PlacaVeiculo);
                            return ticket;
                        }
                    }
                }
            }
            return null;
        }

        // Busca ticket por ID (ou memoria)
        public Ticket ObterTicketPorId(int id)
        {
            if (Conexao.UsarSimulacao)
            {
                foreach (var t in ticketsSimulados)
                {
                    if (t.Id == id) return t;
                }
                return null;
            }

            using (SqlConnection conn = Conexao.ObterConexao())
            {
                string sql = "SELECT Id, PlacaVeiculo, DataEntrada, DataSaida, Vaga, ValorTotal, Status FROM Tickets WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Ticket ticket = new Ticket();
                            ticket.Id = reader.GetInt32(0);
                            ticket.PlacaVeiculo = reader.GetString(1);
                            ticket.DataEntrada = reader.GetDateTime(2);
                            ticket.DataSaida = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3);
                            ticket.Vaga = reader.GetString(4);
                            ticket.ValorTotal = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5);
                            ticket.Status = reader.GetString(6);

                            ticket.Veiculo = veiculoRepo.ObterPorPlaca(ticket.PlacaVeiculo);
                            return ticket;
                        }
                    }
                }
            }
            return null;
        }

        // Atualiza o ticket ao registrar a saida, salvando o valor calculado e a data de saida (ou memoria)
        public void RegistrarSaida(int ticketId, DateTime dataSaida, decimal valorTotal)
        {
            if (Conexao.UsarSimulacao)
            {
                Ticket t = ObterTicketPorId(ticketId);
                if (t != null)
                {
                    t.DataSaida = dataSaida;
                    t.ValorTotal = valorTotal;
                }
                return;
            }

            using (SqlConnection conn = Conexao.ObterConexao())
            {
                string sql = "UPDATE Tickets SET DataSaida = @DataSaida, ValorTotal = @ValorTotal WHERE Id = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@DataSaida", dataSaida);
                    cmd.Parameters.AddWithValue("@ValorTotal", valorTotal);
                    cmd.Parameters.AddWithValue("@Id", ticketId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Registra o pagamento e fecha o ticket usando uma transacao simples do SQL (ou memoria)
        public void PagarTicket(Pagamento pagamento)
        {
            if (Conexao.UsarSimulacao)
            {
                pagamento.Id = proximoIdPagamento++;
                pagamentosSimulados.Add(pagamento);

                Ticket t = ObterTicketPorId(pagamento.TicketId);
                if (t != null)
                {
                    t.Status = "Pago";
                }
                return;
            }

            using (SqlConnection conn = Conexao.ObterConexao())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Grava o pagamento
                        string sqlPagamento = "INSERT INTO Pagamentos (TicketId, TipoPagamento, ValorPago, DataPagamento) VALUES (@TicketId, @TipoPagamento, @ValorPago, @DataPagamento)";
                        using (SqlCommand cmdPag = new SqlCommand(sqlPagamento, conn, trans))
                        {
                            cmdPag.Parameters.AddWithValue("@TicketId", pagamento.TicketId);
                            cmdPag.Parameters.AddWithValue("@TipoPagamento", (int)pagamento.Tipo);
                            cmdPag.Parameters.AddWithValue("@ValorPago", pagamento.ValorPago);
                            cmdPag.Parameters.AddWithValue("@DataPagamento", pagamento.DataPagamento);
                            cmdPag.ExecuteNonQuery();
                        }

                        // 2. Muda o status do Ticket para 'Pago'
                        string sqlTicket = "UPDATE Tickets SET Status = 'Pago' WHERE Id = @TicketId";
                        using (SqlCommand cmdTick = new SqlCommand(sqlTicket, conn, trans))
                        {
                            cmdTick.Parameters.AddWithValue("@TicketId", pagamento.TicketId);
                            cmdTick.ExecuteNonQuery();
                        }

                        trans.Commit();
                    }
                    catch (Exception)
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
