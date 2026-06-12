using System;

namespace Estacionamento.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string PlacaVeiculo { get; set; }
        public DateTime DataEntrada { get; set; }
        public DateTime? DataSaida { get; set; }
        public string Vaga { get; set; }
        public decimal? ValorTotal { get; set; }
        public string Status { get; set; } // "Aberto" ou "Pago"

        // Objeto do veiculo associado
        public Veiculo Veiculo { get; set; }

        public Ticket()
        {
            PlacaVeiculo = "";
            Vaga = "";
            Status = "Aberto";
        }
    }
}
