namespace JokenpoClasses;

public class JogadorHumano : Jogador
{
    public JogadorHumano(string nome) : base(nome) { }

    public override OpcaoJogo Escolher()
    {
        Console.Write("\nEscolha (1-Pedra, 2-Papel, 3-Tesoura): ");
        int escolha = int.Parse(Console.ReadLine() ?? "1");

        return escolha switch
        {
            1 => new Pedra(),
            2 => new Papel(),
            3 => new Tesoura(),
            _ => new Pedra()
        };
    }
}

