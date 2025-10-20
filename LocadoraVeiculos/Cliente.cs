using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocadoraVeiculos
{
    public abstract class Cliente
    {
        public int IdCliente { get; set;}
        public string Nome {  get; set;}
        public string Telefone {  get; set;}
        public string Email {  get; set;}
        public Endereco endereco { get; set;}

        public Cliente()
        {
        
        }
        public Cliente(int IdCliente, string Nome, string Telefone, string Email, Endereco endereco)
        {
            this.IdCliente = IdCliente;
            this.Nome = Nome;
            this.Telefone = Telefone;
            this.Email = Email;
            this.endereco = endereco;
        }

        public override string ToString()
        {
            return $" id: {this.IdCliente}\n" +
                $"Nome {this.Nome}\n" +
                $"Telefone: {this.Telefone}\n" +
                $"Email: {this.Email}\n" +
                $"Endereço: {this.endereco.ToString()}\n";
        }
    }
}
