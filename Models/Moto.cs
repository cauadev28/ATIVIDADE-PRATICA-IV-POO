using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public class Moto : Veiculo
    {
        public Moto() : base()
        {
            Tipo = TipoVeiculo.Moto;
        }

        // Moto custa R$5 por hora
        public override decimal CalcularValor(double horas)
        {
            return (decimal)horas * 5.00m;
        }
    }
}
