using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Caminhao : Veiculo
    {
        // Taxa extra fixa de R$ 15,00 por ser um veiculo grande
        public decimal TaxaExtra { get; set; }

        public Caminhao() : base()
        {
            Tipo = TipoVeiculo.Caminhao;
            TaxaExtra = 15.00m;
        }

        // Caminhao custa R$18 por hora mais a taxa extra
        public override decimal CalcularValor(double horas)
        {
            return ((decimal)horas * 18.00m) + TaxaExtra;
        }
    }
}
