using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Carro : Veiculo
    {
        public Carro() : base()
        {
            Tipo = TipoVeiculo.Carro;
        }

        // Carro custa R$10 por hora
        public override decimal CalcularValor(double horas)
        {
            return (decimal)horas * 10.00m;
        }
    }
}
