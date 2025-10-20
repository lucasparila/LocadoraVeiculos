using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocadoraVeiculos
{
    public class Caminhao : Veiculo
    {
        public float CapacidadeCarga {  get; set; }
        public string TipoCarroceria {  get; set; }

        public Caminhao() { }
        public Caminhao(string Marca, string Modelo, int AnoFabricacao, int AnoModelo, string Placa, string Cor, float PotenciaMotor, string TipoCombustivel,double ValorDiaria, float CapacidadeCarga, string TipoCarroceria) :
             base(Marca, Modelo, AnoFabricacao, AnoModelo, Placa, Cor, PotenciaMotor, TipoCombustivel, ValorDiaria)
        {
            this.TipoCarroceria = TipoCarroceria;
            this.CapacidadeCarga = CapacidadeCarga;
        }

        public override string ToString()
        {
            return base.ToString() +
                $"Capacidade de Carga: {this.CapacidadeCarga}\n" +
                $"Carroceria: {this.TipoCarroceria}";
        }
    }
}
