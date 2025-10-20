using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocadoraVeiculos
{
    public class ClienteJuridico : Cliente
    {
        public string Cnpj { get; set;}
        public DateOnly DataFundacao {  get; set;}

        public ClienteJuridico(int IdCliente, string Nome, string Telefone, string Email, Endereco endereco, string Cnpj, DateOnly DataFundacao) :
             base(IdCliente, Nome, Telefone, Email, endereco)
        {
            this.Cnpj = Cnpj;
            this.DataFundacao = DataFundacao;
        }

        public override string ToString()
        {
            return base.ToString() +
                $"CNPJ: {this.Cnpj}\n" +
                $"Data de Fundação: {this.DataFundacao}";
        }
    }
}
