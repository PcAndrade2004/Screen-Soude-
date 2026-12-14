using System.Threading.Channels;

string mensagemDeBoasVindas = "\nBoas Vindas ao Screen Sound";

//List<string> bandas = new List<string>();

//Criando o dicionário de Bandas
Dictionary<string, List<int>> bandasRegistradas = new Dictionary<string, List<int>>();
bandasRegistradas.Add("Calipso", new List<int> {10, 8, 6});
bandasRegistradas.Add("Link Park", new List<int> {2, 9, 3});

//criando uma função que isola nosso código
void boasVindas()
{
    Console.WriteLine(@"
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░");
}

//Função que exibe os menus
void exibirOpcoesDoMenu()
{
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para listar uma banda");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para exibir a média de uma banda");
    Console.WriteLine("Digite 0 para sair");

    Console.Write("\nDigite a sua opção: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoLida = Convert.ToInt32(opcaoEscolhida);

    switch (opcaoLida)
    {
        case 1:
            ResgitrarBanda();
            Console.Clear();
            exibirOpcoesDoMenu();
            break;

        case 2:
            listarBandasResgistradas();
            Console.Clear();
            exibirOpcoesDoMenu();
            break;

        case 3:
            AvaliarBanda();
            break;

        case 4:
            Console.WriteLine("Opção escolhida foi a número 4");
            break;

        case 0:
            Environment.Exit(9);
            Console.WriteLine("Sair");
            break;

        default:
                    Console.WriteLine("Opção Inválida");
            break;
        
                
            }
        }
        
        boasVindas();
        Console.WriteLine(mensagemDeBoasVindas);
        exibirOpcoesDoMenu();


//Criando o menu de opções 
void ResgitrarBanda ()
{
    Console.Clear();
    ExibirTituloDaOpcao("Registro de bandas");
    Console.Write("Digite o nome da banda para registro: ");
    string nomeBanda = Console.ReadLine()!;
    bandasRegistradas.Add(nomeBanda, new List<int>());
    Console.WriteLine($"Banda {nomeBanda} foi registrada com sucesso!");
    Thread.Sleep(2000);
    Console.Clear();
}   


void listarBandasResgistradas()
{
    Console.Clear();
    ExibirTituloDaOpcao("Exibindo lista de bandas");
    foreach (var banda in bandasRegistradas)
    {
        Console.WriteLine($"Banda: {banda.Key}");
    }
    Console.WriteLine("\nDigite uma tecla para voltar para o menu anterior");
    Console.ReadKey();
   
}

void ExibirTituloDaOpcao(string texto)
{
    // Criando um função que formata o nosso titulo
    int quantidadeLetras = texto.Length;
    string asteriscos = string.Empty.PadLeft(quantidadeLetras, '*');
    Console.WriteLine(asteriscos);
    Console.WriteLine(texto);
    Console.WriteLine(asteriscos + "\n");
}

void AvaliarBanda()
{
    // digite qual banda você quer avaliar 
    Console.WriteLine("Qual banda você quer avaliar? ");
    string nomeBanda = Console.ReadLine()!;

    // verificar se a banda já existe no dicionário e atribuir uma nota 
    // Senã, voltar para o Menu princípal
    if (bandasRegistradas.ContainsKey(nomeBanda))
    {
        Console.Clear();
        ExibirTituloDaOpcao("Avaliar Banda");
        Console.Write($"\\nQual a nota que a banda {nomeBanda} merece? ");
        int nota = int.Parse(Console.ReadLine()!);
        bandasRegistradas[nomeBanda].Add(nota);
        Console.WriteLine($"A nota {nota} foi registrada com sucesso para a banda {nomeBanda}");
        Thread.Sleep(2000);
        Console.Clear();
        exibirOpcoesDoMenu();
    }
    else
    {

        Console.WriteLine($"A banda {nomeBanda} não foi encontrado! ");
        Console.ReadKey();
        Console.Clear();
        exibirOpcoesDoMenu();
        
    }
    
}





        
Console.ReadKey();