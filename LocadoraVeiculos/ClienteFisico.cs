using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocadoraVeiculos
{
    public class ClienteFisico : Cliente
    {
        public string Cpf {  get; set; }
        public DateOnly DataNascimento {  get; set; }

        public ClienteFisico()
        {

        }
        public ClienteFisico(int IdCliente, string Nome, string Telefone, string Email, Endereco endereco, string Cpf, DateOnly DataNascimento) : 
            base ( IdCliente, Nome, Telefone, Email, endereco)
        {
            this.Cpf = Cpf;
            this.DataNascimento = DataNascimento;
        }

        public override string ToString()
        {
            return base.ToString() + 
                $"CPF: {this.Cpf}\n" +
                $"Data de Nascimento: {this.DataNascimento}";
        }
    }
}
