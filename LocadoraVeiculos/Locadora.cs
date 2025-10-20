using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocadoraVeiculos
{
    public class Locadora
    {
        List<Veiculo> veiculos;
        List<Cliente> clientes;
        List<Locacao> locacoes;

        public Locadora()
        {
            this.veiculos = new List<Veiculo>();
            this.locacoes = new List<Locacao>();
            this.clientes = new List<Cliente>();
            PopularListas();
        }


        public int TamanhoLista()
        {
            return clientes.Count;
        }
        private void PopularListas()
        {
            // 1–4: Carros

            veiculos.Add(new Carro("Toyota", "Corolla", 2021, 2022, "ABC1D23", "Prata", 2.0f, "Flex", 250.0, 4, "Sedan", "Automática"));
            veiculos.Add(new Carro("Honda", "Civic", 2020, 2021, "BCD2E34", "Preto", 1.8f, "Flex", 240.0, 4, "Sedan", "Manual"));
            veiculos.Add(new Carro("Chevrolet", "Onix", 2022, 2023, "CDE3F45", "Branco", 1.0f, "Gasolina", 180.0, 4, "Hatch", "Automática"));
            veiculos.Add(new Carro("Volkswagen", "T-Cross", 2023, 2024, "DEF4G56", "Cinza", 1.4f, "Flex", 270.0, 4, "SUV", "Automática"));

            // 5–7: Motos
            veiculos.Add(new Moto("Yamaha", "MT-07", 2021, 2021, "EFG5H67", "Azul", 0.689f, "Gasolina", 150.0, "Naked", "Elétrica"));
            veiculos.Add(new Moto("Honda", "CG 160", 2019, 2020, "FGH6I78", "Vermelha", 160, "Gasolina", 100.0, "Street", "Pedal"));
            veiculos.Add(new Moto("BMW", "R 1250 GS", 2022, 2023, "GHI7J89", "Preta", 1.254f, "Gasolina", 220.0, "Adventure", "Elétrica"));

            // 8–10: Caminhões
            veiculos.Add(new Caminhao("Volvo", "FH 540", 2020, 2021, "HIJ8K90", "Branco", 12.8f, "Diesel", 600.0, 45000f, "Baú"));
            veiculos.Add(new Caminhao("Scania", "R 440", 2019, 2020, "IJK9L01", "Azul", 12.7f, "Diesel", 580.0, 42000f, "Graneleiro"));
            veiculos.Add(new Caminhao("Mercedes-Benz", "Actros 2651", 2021, 2022, "JKL0M12", "Prata", 12.8f, "Diesel", 620.0, 48000f, "Cegonheira"));


            // clientes

            clientes.Add(new ClienteFisico(1, "Ana Souza", "11987654321", "ana.souza@email.com",
                   new Endereco("Rua das Flores", 123, "Moca", "São Paulo", "SP", "01000-000"),
                   "123.456.789-00", new DateOnly(1990, 5, 21)));

            clientes.Add(new ClienteFisico(2, "Carlos Pereira", "21999887766", "carlos.pereira@email.com",
                    new Endereco("Av. Atlântica", 456, "Lapa", "Rio de Janeiro", "RJ", "22000-000"),
                    "987.654.321-00", new DateOnly(1985, 10, 12)));

            clientes.Add(new ClienteFisico(3, "Juliana Lima", "31988887777", "juliana.lima@email.com",
                    new Endereco("Rua Afonso Pena", 789, "Monte Carlos", "Belo Horizonte", "MG", "30130-000"),
                    "321.654.987-00", new DateOnly(1995, 1, 30)));

            clientes.Add(new ClienteFisico(4, "Rafael Oliveira", "41977776655", "rafael.oliveira@email.com",
                    new Endereco("Rua XV de Novembro", 101,"Menino Deus", "Curitiba", "PR", "80020-000"),
                    "654.321.987-00", new DateOnly(1988, 8, 15)));

            clientes.Add(new ClienteFisico(5, "Beatriz Mendes", "51966665544", "beatriz.mendes@email.com",
                    new Endereco("Av. Ipiranga", 222,"Charpas", "Porto Alegre", "RS", "90035-000"),
                    "789.123.456-00", new DateOnly(1993, 11, 9)));

            // --- Clientes Jurídicos ---
            clientes.Add(new ClienteJuridico(6, "Tech Solutions LTDA", "1133224455", "contato@techsolutions.com.br",
                    new Endereco("Rua das Acácias", 333, "Brasilandia", "São Paulo", "SP", "04000-000"),
                    "12.345.678/0001-90", new DateOnly(2010, 3, 15)));

            clientes.Add(new ClienteJuridico(7, "Auto Peças Brasil", "1144556677", "vendas@autopecasbr.com",
                    new Endereco("Av. dos Bandeirantes", 444, "Saltos", "Campinas", "SP", "13000-000"),
                    "98.765.432/0001-12", new DateOnly(2005, 6, 10)));

            clientes.Add(new ClienteJuridico(8, "Construtora Alfa SA", "1133665599", "contato@construtoraalfa.com",
                    new Endereco("Rua das Palmeiras", 555,"Vila Sonia", "Santos", "SP", "11000-000"),
                    "55.444.333/0001-00", new DateOnly(2012, 9, 20)));

            clientes.Add(new ClienteJuridico(9, "Supermercado Real", "1122113344", "suporte@superreal.com",
                    new Endereco("Av. Brasil", 666,"Lajes", "Niterói", "RJ", "24000-000"),
                    "77.888.999/0001-45", new DateOnly(2000, 1, 5)));
             clientes.Add(new ClienteJuridico(10, "Translog Transportes", "1155778899", "logistica@translog.com",
                    new Endereco("Rodovia BR-116", 777,"Nova Odessa", "Curitiba", "PR", "83000-000"),
                        "33.222.111/0001-78", new DateOnly(2018, 7, 2)));

        }

        public List<Veiculo> ExibirVeiculos()
        {
            return veiculos.ToList();
        }
        public List<Cliente> ExibirClientes()
        {
            return clientes.ToList();
        }

        public List<Locacao> ExibirLocacoes()
        {
            return locacoes.ToList();
        }

        private bool ClienteExiste(Cliente cliente)
        {
            foreach (var c in clientes)
            {
                if (c.Equals(cliente))
                {
                    return true;
                }
            }
            return false;
        }
        public bool RealizarLocacao(Locacao locacao)
        {
            if (locacao.VeiculoAlugado.Disponivel)
            {
                this.locacoes.Add(locacao);
                locacao.VeiculoAlugado.Disponivel = false;
                return true;
            }
            return false;
        }

        public bool CadastrarCliente(Cliente cliente)
        {
            if (!ClienteExiste(cliente))
            {
                this.clientes.Add(cliente);
                return true;
            }
            return false;
        }

        public void CadastrarVeiculo(Veiculo veiculo)
        {
            this.veiculos.Add(veiculo);
        }

        public Cliente BuscarCliente(string nome)
        {
            foreach (var c in this.clientes)
            {
                if (c.Nome == nome)
                {
                    return c;
                }
            }
            return null;
        }

        public Cliente BuscarCliente(int id)
        {
            foreach(var c in this.clientes)
            {
                if(c.IdCliente == id)
                {
                    return c;
                }
            }
            return null;
        }

        public Veiculo BuscarVeiculoModelo(string modelo)
        {
            foreach(var v in this.veiculos)
            {
                if(v.Modelo == modelo)
                {
                    return v;
                }
            }
            return null;
        }

        public Veiculo BuscarVeiculoPlaca(string placa)
        {
            foreach (var v in this.veiculos)
            {
                if (v.Placa == placa)
                {
                    return v;
                }
            }
            return null;
        }

    }
}
