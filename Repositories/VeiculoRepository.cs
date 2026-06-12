using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Estacionamento.Data;
using Estacionamento.Models;
using Estacionamento.Enums;

namespace Estacionamento.Repositories
{
    public class VeiculoRepository
    {
        // Lista estatica para simulacao na memoria
        private static List<Veiculo> veiculosSimulados = new List<Veiculo>();

        // Salva um veiculo no banco de dados usando ADO.NET simples (ou memoria)
        public void Cadastrar(Veiculo veiculo)
        {
            if (Conexao.UsarSimulacao)
            {
                veiculosSimulados.Add(veiculo);
                return;
            }

            using (SqlConnection conn = Conexao.ObterConexao())
            {
                string sql = "INSERT INTO Veiculos (Placa, Modelo, Cor, Tipo) VALUES (@Placa, @Modelo, @Cor, @Tipo)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Placa", veiculo.Placa);
                    cmd.Parameters.AddWithValue("@Modelo", veiculo.Modelo);
                    cmd.Parameters.AddWithValue("@Cor", veiculo.Cor);
                    cmd.Parameters.AddWithValue("@Tipo", (int)veiculo.Tipo);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Busca um veiculo pela placa e instancia a classe filha correspondente (ou na memoria)
        public Veiculo ObterPorPlaca(string placa)
        {
            if (Conexao.UsarSimulacao)
            {
                foreach (var v in veiculosSimulados)
                {
                    if (v.Placa.Equals(placa, StringComparison.OrdinalIgnoreCase))
                    {
                        return v;
                    }
                }
                return null;
            }

            using (SqlConnection conn = Conexao.ObterConexao())
            {
                string sql = "SELECT Placa, Modelo, Cor, Tipo FROM Veiculos WHERE Placa = @Placa";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Placa", placa);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            TipoVeiculo tipo = (TipoVeiculo)reader.GetInt32(3);
                            Veiculo veiculo;

                            // Polimorfismo: instanciando a classe especifica
                            switch (tipo)
                            {
                                case TipoVeiculo.Carro:
                                    veiculo = new Carro();
                                    break;
                                case TipoVeiculo.Moto:
                                    veiculo = new Moto();
                                    break;
                                case TipoVeiculo.Caminhao:
                                    veiculo = new Caminhao();
                                    break;
                                default:
                                    throw new Exception("Tipo de veiculo desconhecido no banco.");
                            }

                            veiculo.Placa = reader.GetString(0);
                            veiculo.Modelo = reader.GetString(1);
                            veiculo.Cor = reader.GetString(2);

                            return veiculo;
                        }
                    }
                }
            }
            return null;
        }
    }
}
