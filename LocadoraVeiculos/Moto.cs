using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocadoraVeiculos
{
    public class Moto : Veiculo
    {
        public string Estilo { get; set; }
        public string TipoPartida {  get; set; }


        public Moto() { }
        public Moto(string Marca, string Modelo, int AnoFabricacao, int AnoModelo, string Placa, string Cor, float PotenciaMotor,string TipoCombustivel,double ValorDiaria, string Estilo, string TipoPartida) :
            base(Marca, Modelo, AnoFabricacao, AnoModelo, Placa, Cor, PotenciaMotor, TipoCombustivel, ValorDiaria){
            this.TipoPartida = TipoPartida;
            this.Estilo = Estilo;
        }

        public override string ToString()
        {
            return base.ToString() +
                $"Partida {this.TipoPartida}\n" +
                $"Estilo: {this.Estilo}";
        }

    }
        
    }

