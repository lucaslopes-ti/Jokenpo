namespace Jokenpo;

public class Jogo
{
    private JogadorHumano jogador1;
    private JogadorComputador jogador2;

    public Jogo(string nomeJogador)
    {
        jogador1 = new JogadorHumano(nomeJogador);
        jogador2 = new JogadorComputador("Computador");
    }

    public void Iniciar()
    {
        Console.WriteLine("=== PEDRA, PAPEL E TESOURA ===\n");

        for (int rodada = 1; rodada <= 3; rodada++)
        {
            Console.WriteLine($"--- RODADA {rodada} ---");
            
            Opcao escolha1 = jogador1.Escolher();
            Opcao escolha2 = jogador2.Escolher();

            Console.WriteLine($"{jogador1.Nome}: {escolha1}");
            Console.WriteLine($"{jogador2.Nome}: {escolha2}");

            if (escolha1 == escolha2)
            {
                Console.WriteLine("Empate!\n");
                continue;
            }

            bool jogador1Venceu = (escolha1 == Opcao.Pedra && escolha2 == Opcao.Tesoura) ||
                                  (escolha1 == Opcao.Papel && escolha2 == Opcao.Pedra) ||
                                  (escolha1 == Opcao.Tesoura && escolha2 == Opcao.Papel);

            if (jogador1Venceu)
            {
                VITORIA(jogador1, rodada);
                DERROTA(jogador2, rodada);
                jogador1.Pontos++;
            }
            else
            {
                VITORIA(jogador2, rodada);
                DERROTA(jogador1, rodada);
                jogador2.Pontos++;
            }
        }

        Console.WriteLine($"\nRESULTADO: {jogador1.Nome} {jogador1.Pontos} x {jogador2.Pontos} {jogador2.Nome}");
    }

    public void VITORIA(Jogador jogador, int rodada)
    {
        Console.WriteLine($"VITORIA! {jogador.Nome} venceu a rodada {rodada}!\n");
    }

    public void DERROTA(Jogador jogador, int rodada)
    {
        Console.WriteLine($"DERROTA! {jogador.Nome} perdeu a rodada {rodada}.\n");
    }
}

