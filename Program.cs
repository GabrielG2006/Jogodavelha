using System;

namespace JogoDaVelha
{
    internal class Program
    {
        static char[,] tabuleiro = new char[3, 3];
        static bool jogoAcabou = false;
        static char jogadorAtual = 'X';

        private static void Main(string[] args)
        {
            IniciarJogo();

            while (!jogoAcabou)
            {
                Console.Clear();
                DesenhaTela();
                ProcessaJogada();
                jogoAcabou = VerificaVencedor() || VerificaEmpate();
                if (!jogoAcabou)
                    jogadorAtual = jogadorAtual == 'X' ? 'O' : 'X';
            }

            Console.Clear();
            DesenhaTela();
            if (VerificaVencedor())
            {
                // O jogadorAtual foi alternado apenas quando o jogo não havia acabado,
                // então o vencedor é o jogador atual (não alternado após a jogada vencedora).
                Console.WriteLine($"Jogador {jogadorAtual} venceu!");
            }
            else
            {
                Console.WriteLine("Empate!");
            }

            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey(true);
        }

        static void IniciarJogo()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    tabuleiro[i, j] = ' ';
        }

        static void DesenhaTela()
        {
            Console.WriteLine("   0   1   2");
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"{i} ");
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($" {tabuleiro[i, j]} ");
                    if (j < 2) Console.Write("|");
                }
                Console.WriteLine();
                if (i < 2) Console.WriteLine("  ---+---+---");
            }
            Console.WriteLine();
            Console.WriteLine($"Jogador atual: {jogadorAtual}");
        }

        static void ProcessaJogada()
        {
            int linha = -1, coluna = -1;
            while (true)
            {
                Console.Write($"Jogador {jogadorAtual}, escolha a linha (0-2): ");
                var linhaInput = Console.ReadLine();
                Console.Write($"Escolha a coluna (0-2): ");
                var colunaInput = Console.ReadLine();

                if (!int.TryParse(linhaInput, out linha) || !int.TryParse(colunaInput, out coluna))
                {
                    Console.WriteLine("Entrada inválida. Use números entre 0 e 2. Pressione Enter para tentar novamente.");
                    Console.ReadLine();
                    Console.Clear();
                    DesenhaTela();
                    continue;
                }

                if (linha < 0 || linha > 2 || coluna < 0 || coluna > 2)
                {
                    Console.WriteLine("Coordenadas fora do intervalo. Pressione Enter para tentar novamente.");
                    Console.ReadLine();
                    Console.Clear();
                    DesenhaTela();
                    continue;
                }

                if (tabuleiro[linha, coluna] != ' ')
                {
                    Console.WriteLine("Posição já ocupada. Pressione Enter para tentar novamente.");
                    Console.ReadLine();
                    Console.Clear();
                    DesenhaTela();
                    continue;
                }

                tabuleiro[linha, coluna] = jogadorAtual;
                break;
            }
        }

        static bool VerificaVencedor()
        {
            // Linhas
            for (int i = 0; i < 3; i++)
                if (tabuleiro[i, 0] != ' ' && tabuleiro[i, 0] == tabuleiro[i, 1] && tabuleiro[i, 1] == tabuleiro[i, 2])
                    return true;

            // Colunas
            for (int j = 0; j < 3; j++)
                if (tabuleiro[0, j] != ' ' && tabuleiro[0, j] == tabuleiro[1, j] && tabuleiro[1, j] == tabuleiro[2, j])
                    return true;

            // Diagonais
            if (tabuleiro[0, 0] != ' ' && tabuleiro[0, 0] == tabuleiro[1, 1] && tabuleiro[1, 1] == tabuleiro[2, 2])
                return true;
            if (tabuleiro[0, 2] != ' ' && tabuleiro[0, 2] == tabuleiro[1, 1] && tabuleiro[1, 1] == tabuleiro[2, 0])
                return true;

            return false;
        }

        static bool VerificaEmpate()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (tabuleiro[i, j] == ' ')
                        return false;
            return true;
        }
    }
}