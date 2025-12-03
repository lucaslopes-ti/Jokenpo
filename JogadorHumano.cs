namespace Jokenpo;

public class JogadorHumano : Jogador
{
    public JogadorHumano(string nome) : base(nome) { }

    public override Opcao Escolher()
    {
        Console.Write("\nEscolha (1-Pedra, 2-Papel, 3-Tesoura): ");
        int escolha = int.Parse(Console.ReadLine() ?? "1");
        return (Opcao)escolha;
    }
}

