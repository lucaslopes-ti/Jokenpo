namespace JokenpoClasses;

public class JogadorComputador : Jogador
{
    private Random random = new Random();

    public JogadorComputador(string nome) : base(nome) { }

    public override OpcaoJogo Escolher()
    {
        int escolha = random.Next(1, 4);
        return escolha switch
        {
            1 => new Pedra(),
            2 => new Papel(),
            3 => new Tesoura(),
            _ => new Pedra()
        };
    }
}

