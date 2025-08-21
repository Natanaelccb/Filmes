using System;
using System.Collections.Generic;

class Program
{
    static void Cinema(string cinema)
    {
        Console.WriteLine(cinema);
    }

    public static void Main(string[] args)
    {
        Cinema("Topázio Cinema");

        string nome;
        string nomefilme;
        int idade;
        string fileira;
        int numeroassento;

        // Cadastro de filmes disponíveis
        List<string> Filmes = new List<string>
        {
            "IT: A Coisa",
            "O Exorcista",
            "Atividade Paranormal",
            "Annabelle",
            "Pânico 4",
            "Premonição",
            "O Caçador de Bruxas"
        };

        Console.WriteLine("\nDigite seu Nome:");
        nome = Console.ReadLine();

        Console.WriteLine("\nFilmes disponíveis:");

        // Exibir filmes com numeração usando foreach
        int contador = 1;// vai numerar a quantidade de filmes disponiveis
        foreach (string filme in Filmes)
        {
            Console.WriteLine($"{contador} - {filme}");
            contador++;
        }

        Console.WriteLine("\nSelecione o número do filme:");
        int escolha = int.Parse(Console.ReadLine());

       // Verifica se a escolha é válida
        if (escolha < 1 || escolha > Filmes.Count)
        {
            Console.WriteLine("Opção inválida!");
            return;
        }

        // Armazena o filme escolhido
        nomefilme = Filmes[escolha - 1];

        Console.WriteLine("\nSelecione a fileira (A, B, C, D...):");
        fileira = Console.ReadLine();

        Console.WriteLine("\nDigite sua idade:");
        idade = int.Parse(Console.ReadLine());

        if (idade < 18)
        {
            Console.WriteLine("Você não tem permissão para acessar o filme.");
            return; // encerra o programa
        }

        Console.WriteLine("\nDigite o número do assento:");
        numeroassento = int.Parse(Console.ReadLine());

        // Exibe o ingresso final
        Console.WriteLine("\n--- INGRESSO ---");
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Filme: {nomefilme}");
        Console.WriteLine($"Idade: {idade}");
        Console.WriteLine($"Fileira: {fileira}");
        Console.WriteLine($"Assento: {numeroassento}");
        Console.WriteLine("Acesso ao filme permitido!");
    }
}
