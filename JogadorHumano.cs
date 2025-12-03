namespace Jokenpo;

public class JogadorHumano : Jogador
{
    public JogadorHumano(string nome) : base(nome)
    {
    }

    public override Opcao Escolher()
    {
        Console.WriteLine("\nEscolha sua opção:");
        Console.WriteLine("1 - Pedra");
        Console.WriteLine("2 - Papel");
        Console.WriteLine("3 - Tesoura");
        Console.Write("Digite sua escolha: ");

        int escolha;
        while (!int.TryParse(Console.ReadLine(), out escolha) || escolha < 1 || escolha > 3)
        {
            Console.Write("Opção inválida! Digite 1, 2 ou 3: ");
        }

        return (Opcao)escolha;
    }
}

