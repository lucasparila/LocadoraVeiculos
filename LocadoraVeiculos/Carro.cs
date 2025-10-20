using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocadoraVeiculos
{
    public class Carro : Veiculo
    {
        public int NumeroPortas { get; set; }
        public string TipoCarroceria { get; set;}
        public string Transmissao { get; set;}

        public Carro()
        {

        }
        public Carro(string Marca, string Modelo, int AnoFabricacao, int AnoModelo, string Placa, string Cor, float PotenciaMotor, string TipoCombustivel,double ValorDiaria,int numeroPortas, string tipoCarroceria, string transmissao): 
            base(Marca, Modelo, AnoFabricacao, AnoModelo, Placa, Cor, PotenciaMotor, TipoCombustivel, ValorDiaria)
        { 
            this.NumeroPortas = numeroPortas;
            this.TipoCarroceria = tipoCarroceria;
            this.Transmissao = transmissao;
        }

        public override string ToString()
        {
            return base.ToString() +
                $"Numero de portas {this.NumeroPortas}\n" +
                $"Tipo de Carroceria: {this.TipoCarroceria}\n" +
                $"Transmissão: {this.Transmissao}";
        }

        
    }
}
