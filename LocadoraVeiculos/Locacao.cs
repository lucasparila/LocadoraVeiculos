using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocadoraVeiculos
{
    public class Locacao
    {
        public Cliente ClienteResponsavel {  get; set; }
        public Veiculo VeiculoAlugado {  get; set; }
        public int Diarias {  get; set; }
        public double ValorAluguel {  get; set; }

        public Locacao(Cliente ClienteResponsavel, Veiculo VeiculoAlugado, int diarias)
        {
            this.ClienteResponsavel= ClienteResponsavel;
            this.VeiculoAlugado= VeiculoAlugado;
            this.Diarias= diarias;
            this.ValorAluguel = CalcularAluguel();
        }

        private double CalcularAluguel()
        {
            return this.Diarias * this.VeiculoAlugado.ValorDiaria;
        }

        public override string ToString()
        {
            return $"Nome Cliente: {this.ClienteResponsavel.Nome}\n" +
                $"Telefone Cliente: {this.ClienteResponsavel.Telefone}\n" +
                $"Endereço do Cliente: {this.ClienteResponsavel.endereco.ToString()}\n" +
                $"Marca do Veiculo: {this.VeiculoAlugado.Marca}\n" +
                $"Modelo do Veiculo: {this.VeiculoAlugado.Modelo}\n" +
                $"Cor do Veiculo: {this.VeiculoAlugado.Cor}\n" +
                $"Placa: {this.VeiculoAlugado.Placa}\n" +
                $"Diaria(s): {this.Diarias}\n" +
                $"Valor do Aluguel: R${this.ValorAluguel}";

        }



    }

    

   
}
