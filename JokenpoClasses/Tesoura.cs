namespace JokenpoClasses;

public class Tesoura : OpcaoJogo
{
    public Tesoura() : base("Tesoura") { }

    public override bool Vence(OpcaoJogo outra)
    {
        return outra is Papel;
    }
}

