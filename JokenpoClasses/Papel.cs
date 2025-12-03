namespace JokenpoClasses;

public class Papel : OpcaoJogo
{
    public Papel() : base("Papel") { }

    public override bool Vence(OpcaoJogo outra)
    {
        return outra is Pedra;
    }
}

