using Estacionamento.Enums;

namespace Estacionamento.Models
{
    public abstract class Veiculo
    {
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Cor { get; set; }
        public TipoVeiculo Tipo { get; protected set; }

        public Veiculo()
        {
            Placa = "";
            Modelo = "";
            Cor = "";
        }

        // Metodo abstrato que sera implementado por cada tipo de veiculo
        public abstract decimal CalcularValor(double horas);
    }
}
