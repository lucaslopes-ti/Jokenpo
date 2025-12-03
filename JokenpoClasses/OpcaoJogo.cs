namespace JokenpoClasses;

public class OpcaoJogo
{
    public string Nome { get; protected set; }

    protected OpcaoJogo(string nome)
    {
        Nome = nome;
    }

    public virtual bool Vence(OpcaoJogo outra)
    {
        return false;
    }
}

