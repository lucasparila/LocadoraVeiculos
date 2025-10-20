using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocadoraVeiculos
{
    public abstract class Veiculo
    {

        public string Marca {  get; set; }
        public string Modelo { get; set; }
        public int AnoFabricacao {  get; set; }
        public int AnoModelo {  get; set; }
        public string Placa { get; set; }
        public string Cor { get; set; }
        public float PotenciaMotor {  get; set; }
        public string TipoCombustivel {  get; set; }
        public double ValorDiaria {  get; set; }
        public bool Disponivel {  get; set; }

        public Veiculo()
        {
            this.Disponivel = true;
        }
        public Veiculo(string Marca, string Modelo, int AnoFabricacao, int AnoModelo, string Placa, string Cor, float PotenciaMotor, string TipoCombustivel, double ValorDiaria ) { 
            this.Marca = Marca;
            this.Modelo = Modelo;
            this.AnoFabricacao = AnoFabricacao;
            this.AnoModelo = AnoModelo;
            this.Placa = Placa;
            this.Cor = Cor;
            this.PotenciaMotor = PotenciaMotor;
            this.TipoCombustivel = TipoCombustivel;
            this.ValorDiaria = ValorDiaria;
            this.Disponivel = true;
        }

        public override string ToString()
        {
            return $"Modelo: {this.Modelo}\n" +
                $"Marca: {this.Marca}\n" +
                $"Ano de Fabricação: {this.AnoFabricacao}\n" +
                $"Ano do Modelo: {this.AnoModelo}\n" +
                $"Motor: {this.PotenciaMotor}\n" +
                $"Cor: {this.Cor}\n" +
                $"Combustível: {this.TipoCombustivel}\n" +
                $"Placa: {this.Placa}\n" +
                $"Valor da Diária: R${this.ValorDiaria}\n" +
                $"Disponibilidade: {(this.Disponivel? "Disponível":"Indisponível")} \n";
        }
    }

}
