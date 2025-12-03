namespace Jokenpo;

public class JogadorHumano : Jogador
{
    public JogadorHumano(string nome) : base(nome) { }

    public override Opcao Escolher()
    {
        Console.Write("\nEscolha (1-Pedra, 2-Papel, 3-Tesoura): ");
        
        int escolha;
        while (!int.TryParse(Console.ReadLine(), out escolha) || escolha < 1 || escolha > 3)
        {
            Console.Write("Opção inválida! Digite 1, 2 ou 3: ");
        }

        return (Opcao)escolha;
    }
}

