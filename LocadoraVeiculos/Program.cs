using LocadoraVeiculos;
void exibirClientes(Locadora locadora)
{
    List<Cliente> clientes = locadora.ExibirClientes();
    Console.Clear();
    Console.WriteLine("######## CLIENTES CADASTRADOS ########");
    Console.WriteLine("__________________________________");
    Console.WriteLine();
    foreach (Cliente cliente in clientes)
    {
        Console.WriteLine(cliente.ToString());
        Console.WriteLine("__________________________________");
        Console.WriteLine();
    }
    Console.ReadLine();
}

void ExibirVeiculos(Locadora locadora)
{
    List<Veiculo> veiculos = locadora.ExibirVeiculos();
    Console.Clear();
    Console.WriteLine("######## VEICULOS CADASTRADOS ########");
    Console.WriteLine("__________________________________");
    Console.WriteLine();
    foreach (Veiculo v in veiculos)
    {
        Console.WriteLine(v.ToString());
        Console.WriteLine("__________________________________");
        Console.WriteLine();
    }
    Console.ReadLine();
}

void ExibirLocacoes(Locadora locadora)
{
    List<Locacao> locacoes = locadora.ExibirLocacoes();
    Console.Clear();
    Console.WriteLine("######## Locações Ativas ########");
    Console.WriteLine("__________________________________");
    Console.WriteLine();
    foreach (Locacao l in locacoes)
    {
        Console.WriteLine(l.ToString());
        Console.WriteLine("__________________________________");
        Console.WriteLine();
    }
    Console.ReadLine();
}

Endereco EntradaEndereco()
{
    Console.Clear();
    Console.WriteLine("---------- Dados de Endereço -----------");
    Console.WriteLine("_____________________________________");
    Console.WriteLine("\n");
    Endereco endereco = new Endereco();
    Console.WriteLine("Rua: ");
    string dado = Console.ReadLine()!;
    endereco.Rua = dado;
    Console.WriteLine("Número: ");
    int numero = int.Parse(Console.ReadLine()!);
    endereco.Numero = numero;
    Console.WriteLine("Bairro: ");
    dado = Console.ReadLine()!;
    endereco.Bairro = dado;
    Console.WriteLine("Cidade: ");
    dado = Console.ReadLine()!;
    endereco.Cidade = dado;
    Console.WriteLine("Estado: ");
    dado = Console.ReadLine()!;
    endereco.Estado = dado;
    Console.WriteLine("Cep: ");
    dado = Console.ReadLine()!;
    endereco.Cep = dado;

    return endereco;
}
void CadastrarPessoa(Locadora locadora, int opcao)
{
  

    Console.Clear();
    Console.WriteLine("---------- Dados Pessoais -----------");
    Console.WriteLine("_____________________________________");
    Console.WriteLine("\n");
    Console.WriteLine("Nome: ");
    string nome = Console.ReadLine()!;
    Console.WriteLine("CPF/CNPJ: ");
    string dado = Console.ReadLine()!;   
    Console.WriteLine("Telefone: ");
    string telefone = Console.ReadLine()!;
    Console.WriteLine("Email: ");
    string email = Console.ReadLine()!;
    Console.WriteLine("Data de Nascimento ou Data de Fundação: ");
    DateOnly data = DateOnly.Parse(Console.ReadLine()!);
    Endereco endereco = EntradaEndereco();
    int id = locadora.TamanhoLista() + 1;

    bool retorno = false;
    if(opcao == 1)
    {
        ClienteFisico cliente = new ClienteFisico(id, nome, telefone, email, endereco, dado, data);
        retorno = locadora.CadastrarCliente(cliente);
    }
    else
    {
        ClienteJuridico cliente = new ClienteJuridico(id, nome, telefone, email, endereco, dado, data);
    }

    if (retorno)
    {
        Console.Clear();
        Console.WriteLine("Cadastro realizado com Sucesso!");
        Console.ReadKey();  
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Erro ao cadastrar! Cliente já cadastrado");

    }

}

void CadastrarVeiculo (Veiculo veiculo)
{
    Console.Clear();
    Console.WriteLine("---------- Dados do Veículo -----------");
    Console.WriteLine("_____________________________________");
    Console.WriteLine("\n");
    Console.WriteLine("Marca: ");
    string dado = Console.ReadLine()!;
    veiculo.Marca = dado;
    Console.WriteLine("Modelo: ");
    dado = Console.ReadLine()!;
    veiculo.Modelo = dado;
    Console.WriteLine("Ano de Fabricação: ");
    int numero = int.Parse(Console.ReadLine()!);
    veiculo.AnoFabricacao = numero;
    Console.WriteLine("Ano do modelo: ");
    numero = int.Parse(Console.ReadLine()!);
    veiculo.AnoModelo = numero;
    Console.WriteLine("Placa: ");
    dado = Console.ReadLine()!;
    veiculo.Placa = dado;
    Console.WriteLine("Cor: ");
    dado = Console.ReadLine()!;
    veiculo.Cor = dado;
    Console.WriteLine("Tipo de Combustível: ");
    dado = Console.ReadLine()!;
    veiculo.TipoCombustivel = dado;
    Console.WriteLine("Potencia do Motor: ");
    float potencia = float.Parse(Console.ReadLine()!);
    veiculo.PotenciaMotor = potencia;
    Console.WriteLine("Valor da Diária: ");
    double valor = double.Parse(Console.ReadLine()!);
    veiculo.ValorDiaria = valor;

} 

void CadastrarCarro (Locadora locadora)
{
    Carro carro = new Carro();
    CadastrarVeiculo(carro);
    Console.WriteLine("Tipo de carroceria: ");
    string dado = Console.ReadLine()!;
    carro.TipoCarroceria = dado;
    Console.WriteLine("Transmissão: ");
    dado = Console.ReadLine()!;
    carro.Transmissao = dado;
    Console.WriteLine("Número de portas: ");
    int numero = int.Parse(Console.ReadLine()!);
    carro.NumeroPortas = numero;
   
    string opcao;
    Console.WriteLine("Confimar Cadastro? 1 - confirmar || 2 - cancelar");
    opcao = Console.ReadLine()!;
   while (opcao != "1" && opcao != "2")
    {
        Console.WriteLine("Escolha 1 ou 2");
    }
    
   if(opcao == "1")
    {
        locadora.CadastrarVeiculo(carro);
        Console.Clear();
        Console.WriteLine("Cadastro realizado com sucesso!");
        Console.ReadKey();
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Cadastro cancelado!");
        Console.ReadKey();
    }
   
}

void CadastrarMoto(Locadora locadora)
{
    Moto moto = new Moto();
    CadastrarVeiculo(moto);
    Console.WriteLine("Estilo: ");
    string dado = Console.ReadLine()!;
    moto.Estilo = dado;
    Console.WriteLine("Tipo de Partida: ");
    dado = Console.ReadLine()!;
    moto.TipoPartida = dado;
   

    string opcao;
    Console.WriteLine("Confimar Cadastro? 1 - confirmar || 2 - cancelar");
    opcao = Console.ReadLine()!;
    while (opcao != "1" && opcao != "2")
    {
        Console.WriteLine("Escolha 1 ou 2");
    }

    if (opcao == "1")
    {
        locadora.CadastrarVeiculo(moto);
        Console.Clear();
        Console.WriteLine("Cadastro realizado com sucesso!");
        Console.ReadKey();
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Cadastro cancelado!");
        Console.ReadKey();
    }
}

void CadastrarCaminhao(Locadora locadora)
{
    Caminhao caminhao = new Caminhao();
    Console.WriteLine("Tipo de Carroceria: ");
    string dado = Console.ReadLine()!;
    caminhao.TipoCarroceria = dado;
    Console.WriteLine("Capacidade de Carga: ");
    float capacidade = float.Parse(Console.ReadLine()!);
    caminhao.CapacidadeCarga = capacidade;

    string opcao;
    Console.WriteLine("Confimar Cadastro? 1 - confirmar || 2 - cancelar");
    opcao = Console.ReadLine()!;
    while (opcao != "1" && opcao != "2")
    {
        Console.WriteLine("Escolha 1 ou 2");
    }

    if (opcao == "1")
    {
        locadora.CadastrarVeiculo(caminhao);
        Console.Clear();
        Console.WriteLine("Cadastro realizado com sucesso!");
        Console.ReadKey();
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Cadastro cancelado!");
        Console.ReadKey();
    }
}
void MenuCadastrarCliente(Locadora locadora)
{
    string opcao;
    do
    {
        Console.Clear();
        Console.WriteLine("######## CADASTRO DE CLIENTE ########");
        Console.WriteLine("_____________________________________");
        Console.WriteLine("1 - Cadastrar Pessoa Física");
        Console.WriteLine("2 - Cadastrar Pessoa Jurídica");
        Console.WriteLine("0 - Voltar ao menu principal");
        opcao = Console.ReadLine()!;

        switch (opcao)
        {
            case "1":
                CadastrarPessoa(locadora, 1);
                break;
            case "2":
                CadastrarPessoa(locadora, 2);
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Escolha uma opção válida");
                break;
        }
        Console.ReadKey();
    } while (opcao != "0");
}

void MenuCadastrarVeiculo(Locadora locadora)
{
    string opcao;
    do
    {
        Console.Clear();
        Console.WriteLine("######## CADASTRO DE Veículos ########");
        Console.WriteLine("_____________________________________");
        Console.WriteLine("1 - Cadastrar Carro");
        Console.WriteLine("2 - Cadastrar Moto");
        Console.WriteLine("3 - Cadastrar Caminhão");
        Console.WriteLine("0 - Voltar ao Menus Principal");
        opcao = Console.ReadLine()!;

        switch (opcao)
        {
            case "1":
                CadastrarCarro(locadora);
                break;
            case "2":
                CadastrarMoto(locadora);
                break;
            case "3":
                CadastrarCaminhao(locadora);
                break;
            case "0":
                break;
            default:
                Console.WriteLine("Escolha uma opção válida");
                break;
        }
        Console.ReadKey();
    } while (opcao != "0");
}

void BuscarCliente(Locadora locadora)
{
    string opcao;
    do
    {
        Console.WriteLine("######## Busca de Cliente ########");
        Console.WriteLine("_____________________________________");
        Console.WriteLine("1 - Buscar Cliente pelo nome");
        Console.WriteLine("2 - Buscar Cliente pelo ID");
        Console.WriteLine("0 - Voltar ao Menu Princiapl");
        opcao = Console.ReadLine()!;

        switch (opcao)
        {
            case "1":
                Console.Clear();
                Console.WriteLine("Digite o Nome Completo: ");
                string nome = Console.ReadLine()!;
                Cliente cliente = locadora.BuscarCliente(nome);
                if (cliente == null)
                {
                    Console.Clear();
                    Console.WriteLine("Cliente não encontrado");
                    Console.ReadKey();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine(cliente.ToString());
                    Console.ReadKey();
                }
                break;
            case "2":
                Console.Clear();
                Console.WriteLine("Digite o ID: ");
                int id = int.Parse(Console.ReadLine()!);
                cliente = locadora.BuscarCliente(id);
                if(cliente == null)
                {
                    Console.Clear();
                    Console.WriteLine("Cliente não encontrado");
                    Console.ReadKey();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine(cliente.ToString());
                    Console.ReadKey();
                }

                    break;
            case "0": 
                Console.WriteLine("Voltando...");
                Console.ReadKey();
                break;
            default:
                Console.WriteLine("Escolha uma opção válida");
                Console.ReadKey();
                break;
        }
    } while (opcao != "0");
    
}

void BuscarVeiculo(Locadora locadora)
{
    string opcao;
    do
    {
        Console.Clear();
        Console.WriteLine("######## Buscar Veículo ########");
        Console.WriteLine("_____________________________________");
        Console.WriteLine("1 - Buscar Veículo pelo modelo");
        Console.WriteLine("2 - Buscar Veículo pela Placa");
        Console.WriteLine("0 - Voltar ao Menu Principal");
        opcao = Console.ReadLine()!;
        switch (opcao)
        {
            case "1":
                Console.Clear();
                Console.WriteLine("Digite o Modelo: ");
                string modelo = Console.ReadLine()!;
                Veiculo veiculo = locadora.BuscarVeiculoModelo(modelo);
                if (veiculo == null)
                {
                    Console.Clear();
                    Console.WriteLine("Veículo não encontrado");
                    Console.ReadKey();
                 }
                else
                {
                    Console.Clear();
                    Console.WriteLine(veiculo.ToString());
                    Console.ReadKey();
                }
               break;
             case "2":
                 Console.Clear();
                 Console.WriteLine("Digite a placa: ");
                 string placa = Console.ReadLine()!;
                veiculo = locadora.BuscarVeiculoPlaca(placa);
                if (veiculo == null)
                {
                    Console.Clear();
                    Console.WriteLine("Veículo não encontrado");
                    Console.ReadKey();
                  
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine(veiculo.ToString());
                    Console.ReadKey();
                }

                break;
            case "0":
                Console.WriteLine("Voltando...");
                Console.ReadKey();
                break;
             default:
                Console.WriteLine("Escolha uma opção válida");
                Console.ReadKey();
                break;
        }
    } while (opcao != "0");

}

void RealizarLocacao(Locadora locadora)
{
    Cliente cliente = null;
    do
    {   
        Console.Clear();
        Console.WriteLine("Digite o ID do Cliente: ");
        int id = int.Parse(Console.ReadLine()!);
        cliente = locadora.BuscarCliente(id);
        if (cliente.Equals(null))
        {
            Console.Clear();
            Console.WriteLine("Não existe cliente com o id informado");
            Console.ReadKey();
        }
    } while (cliente == null);

    Veiculo veiculo = null;
    do
    {
        Console.Clear();
        Console.WriteLine("Digite a placa do Veiculo: ");
        string placa = Console.ReadLine()!;
        veiculo = locadora.BuscarVeiculoPlaca(placa);
        if (veiculo.Equals(null))
        {
            Console.Clear();
            Console.WriteLine("Não existe veiculo com a placa informada");
            Console.ReadKey();
        }
    } while (veiculo.Equals(null));

    Console.WriteLine("Quantas diárias?");
    int diarias = int.Parse(Console.ReadLine()!);

    Locacao locacao = new Locacao(cliente, veiculo, diarias);
    bool retorno = locadora.RealizarLocacao(locacao);
    if (retorno)
    {
        Console.Clear();
        Console.WriteLine("######## Status da Locaçao ########");
        Console.WriteLine("_____________________________________");
        Console.WriteLine("Locação realizada com sucesso!");
        Console.WriteLine(locacao.ToString());
        Console.ReadKey ();
    }


}


Locadora locadora = new Locadora();
string opcao;

do
{
    Console.Clear();
    Console.WriteLine("######## BEM VINDO AO LOCATUDO ########");
    Console.WriteLine();
    Console.WriteLine("1 - Cadastrar Veículo");
    Console.WriteLine("2 - Cadastrar Cliente");
    Console.WriteLine("3 - Realizar Locação");
    Console.WriteLine("4 - Exibir Clientes");
    Console.WriteLine("5 - Exibir Veículos");
    Console.WriteLine("6 - Exibir Locações");
    Console.WriteLine("7 - Buscar Cliente");
    Console.WriteLine("8 - Buscar Veiculo");
    Console.WriteLine("0 - Sair");


    opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":
            MenuCadastrarVeiculo(locadora);
            break;
        case "2":
            MenuCadastrarCliente(locadora);
            break;
        case "3":
            RealizarLocacao(locadora);
            break;
        case "4":
            exibirClientes(locadora);
            break;
        case "5":
            ExibirVeiculos(locadora);
            break;
        case "6":
            ExibirLocacoes(locadora);
            break;
        case "7": 
            BuscarCliente(locadora);
            break;
        case "8":
            BuscarVeiculo(locadora);
            break;
        default:
            Console.WriteLine("Digite uma opção válida.");
            break;
    }

} while (opcao != "0");