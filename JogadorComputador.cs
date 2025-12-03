namespace Jokenpo;

public class JogadorComputador : Jogador
{
    private Random random = new Random();

    public JogadorComputador(string nome) : base(nome) { }

    public override Opcao Escolher()
    {
        return (Opcao)random.Next(1, 4);
    }
}

