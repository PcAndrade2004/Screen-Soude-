<<<<<<< HEAD
<<<<<<< HEAD
Console.WriteLine("Hello, World!  ola tudo bem");
=======
﻿string mensagemDeBoasVindas = "Boas Vindas ao Screen Sound";
=======
﻿string mensagemDeBoasVindas = "\nBoas Vindas ao Screen Sound";
>>>>>>> fox


//criando uma função que isola nosso código
 void boasVindas()
{
    Console.WriteLine(@"
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░");
};

//Função que exibe os menus
void exibirOpcoesDoMenu()
{
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para listar uma banda");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para exibir a média de uma banda");
    Console.WriteLine("Digite -1 para sair");

    Console.Write("\nDigite a sua opção: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoLida = Convert.ToInt32(opcaoEscolhida);

    if (opcaoLida == 1)
    {
        Console.WriteLine($"Você digitou a opção {opcaoEscolhida}");
    }
    };

boasVindas();
Console.WriteLine(mensagemDeBoasVindas);
exibirOpcoesDoMenu();
    

    
    
    Console.ReadKey();
>>>>>>> fox
