namespace Jokenpo;

public class JogadorComputador : Jogador
{
    private readonly Random _random;

    public JogadorComputador(string nome) : base(nome)
    {
        _random = new Random();
    }

    public override Opcao Escolher()
    {
        int escolha = _random.Next(1, 4);
        return (Opcao)escolha;
    }
}

