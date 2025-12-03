namespace Jokenpo;

public class Jogo
{
    private readonly JogadorHumano _jogador1;
    private readonly JogadorComputador _jogador2;
    private const int TotalRodadas = 3;

    public Jogo(string nomeJogador)
    {
        _jogador1 = new JogadorHumano(nomeJogador);
        _jogador2 = new JogadorComputador("Computador");
    }

    public void Iniciar()
    {
        Console.WriteLine("=== JOGO PEDRA, PAPEL E TESOURA ===\n");
        Console.WriteLine($"Bem-vindo, {_jogador1.Nome}!");
        Console.WriteLine($"Você jogará {TotalRodadas} rodadas contra o {_jogador2.Nome}.\n");

        for (int rodada = 1; rodada <= TotalRodadas; rodada++)
        {
            Console.WriteLine($"\n--- RODADA {rodada} ---");
            
            Opcao escolhaJogador1 = _jogador1.Escolher();
            Opcao escolhaJogador2 = _jogador2.Escolher();

            Console.WriteLine($"\n{_jogador1.Nome} escolheu: {escolhaJogador1}");
            Console.WriteLine($"{_jogador2.Nome} escolheu: {escolhaJogador2}");

            DeterminarVencedor(escolhaJogador1, escolhaJogador2, rodada);
        }

        ExibirResultadoFinal();
    }

    private void DeterminarVencedor(Opcao escolha1, Opcao escolha2, int rodada)
    {
        if (escolha1 == escolha2)
        {
            Console.WriteLine("\nEmpate! Ninguém pontua nesta rodada.");
            return;
        }

        bool jogador1Venceu = (escolha1 == Opcao.Pedra && escolha2 == Opcao.Tesoura) ||
                              (escolha1 == Opcao.Papel && escolha2 == Opcao.Pedra) ||
                              (escolha1 == Opcao.Tesoura && escolha2 == Opcao.Papel);

        if (jogador1Venceu)
        {
            VITORIA(_jogador1, rodada);
            DERROTA(_jogador2, rodada);
            _jogador1.Pontos++;
        }
        else
        {
            VITORIA(_jogador2, rodada);
            DERROTA(_jogador1, rodada);
            _jogador2.Pontos++;
        }
    }

    public void VITORIA(Jogador jogador, int rodada)
    {
        Console.WriteLine($"\n🎉 VITÓRIA! {jogador.Nome} venceu a rodada {rodada}!");
    }

    public void DERROTA(Jogador jogador, int rodada)
    {
        Console.WriteLine($"❌ DERROTA! {jogador.Nome} perdeu a rodada {rodada}.");
    }

    private void ExibirResultadoFinal()
    {
        Console.WriteLine("\n\n=== RESULTADO FINAL ===");
        Console.WriteLine($"{_jogador1.Nome}: {_jogador1.Pontos} ponto(s)");
        Console.WriteLine($"{_jogador2.Nome}: {_jogador2.Pontos} ponto(s)");

        if (_jogador1.Pontos > _jogador2.Pontos)
        {
            Console.WriteLine($"\n🏆 PARABÉNS! {_jogador1.Nome} venceu o jogo!");
        }
        else if (_jogador2.Pontos > _jogador1.Pontos)
        {
            Console.WriteLine($"\n💻 {_jogador2.Nome} venceu o jogo!");
        }
        else
        {
            Console.WriteLine("\n🤝 O jogo terminou em empate!");
        }
    }
}

