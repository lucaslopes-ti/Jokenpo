namespace JokenpoClasses;

public class Pedra : OpcaoJogo
{
    public Pedra() : base("Pedra") { }

    public override bool Vence(OpcaoJogo outra)
    {
        return outra is Tesoura;
    }
}

