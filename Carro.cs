using System;
using System.Text.Json.Serialization;

namespace FrotaApp
{
    public class Carro : Veiculo
    {
        [JsonInclude]
        public double ConsumoCombustivel { get; private set; } // km por litro
        private const double INTERVALO_MANUTENCAO = 10000.0; // km

        [JsonConstructor]
        public Carro(string placa, double consumoCombustivel, double odometro = 0, double ultimaManutencao = 0) 
            : base(placa, odometro, ultimaManutencao)
        {
            if (consumoCombustivel <= 0)
                throw new ArgumentException("Consumo de combustível deve ser positivo.");
            ConsumoCombustivel = consumoCombustivel;
        }

        public override string EstimativaManutencao() // polimorfismo
        {
            double kmDesdeManutencao = Odometro - UltimaManutencao;
            double restante = INTERVALO_MANUTENCAO - kmDesdeManutencao;
            if (restante <= 0) return "Manutenção necessária agora (Carro)";
            return $"Faltam {Math.Round(restante, 1)} km para manutenção (Carro)";
        }
    }
}