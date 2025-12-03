using Jokenpo;

Console.WriteLine("=== JOGO PEDRA, PAPEL E TESOURA ===\n");
Console.Write("Digite seu nome: ");
string? nomeJogador = Console.ReadLine();

if (string.IsNullOrWhiteSpace(nomeJogador))
{
    nomeJogador = "Jogador 1";
}

Jogo jogo = new Jogo(nomeJogador);
jogo.Iniciar();

Console.WriteLine("\n\nPressione qualquer tecla para sair...");
Console.ReadKey();

