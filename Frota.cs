using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FrotaApp
{
    public class Frota
    {
        private List<Veiculo> veiculos = new List<Veiculo>();

        public void AdicionarVeiculo(Veiculo v)
        {
            if (v == null) throw new ArgumentNullException(nameof(v));
            veiculos.Add(v);
        }

        public IEnumerable<Veiculo> ListarVeiculos() => veiculos;

        public void RodarTodos(double km) // polimorfismo: usa Rodar da classe concreta (se for override na sublcasse) ou o comportamento herdado da base  
        {
            foreach (var v in veiculos)
            {
                v.Rodar(km);
            }
        }

        public void RelatorioManutencao()
        {
            foreach (var v in veiculos)
            {
                Console.WriteLine(v.ToString());
                Console.WriteLine(" => " + v.EstimativaManutencao());
            }
        }

        public void SalvarEmArquivo(string caminho)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                IncludeFields = true,
                Converters = { new JsonStringEnumConverter() }
            };
            string json = JsonSerializer.Serialize(veiculos, options);
            File.WriteAllText(caminho, json);
        }

        public void CarregarDeArquivo(string caminho)
        {
            if (!File.Exists(caminho)) return;

            var options = new JsonSerializerOptions
            {
                IncludeFields = true,
                Converters = { new JsonStringEnumConverter() }
            };

            string json = File.ReadAllText(caminho);
            var lista = JsonSerializer.Deserialize<List<Veiculo>>(json, options);

            if (lista != null)
                veiculos = lista;
        }
    }
}