using JokenpoClasses;

Console.Write("Digite seu nome: ");
string nome = Console.ReadLine() ?? "Jogador 1";

Jogo jogo = new Jogo(nome);
jogo.Iniciar();

Console.ReadKey();

