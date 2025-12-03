namespace Jokenpo;

public class Jogador
{
    public string Nome { get; protected set; }
    public int Pontos { get; set; }

    protected Jogador(string nome)
    {
        Nome = nome;
        Pontos = 0;
    }

    public virtual Opcao Escolher()
    {
        // Implementação padrão - será sobrescrita pelas classes filhas
        return Opcao.Pedra;
    }
}

