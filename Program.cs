using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace X_e_O_JOGO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Define o título da janela do console e inicia o loop principal do jogo
            Console.Title = "Jogo da Velha";
            var game = new TicTacToeGame();
            game.Run();
        }
    }

    class TicTacToeGame
    {
        private Board board = new Board();
        private int scoreX = 0;
        private int scoreO = 0;
        private int draws = 0;

        public void Run()
        {
            // Loop principal do programa. Exibe o menu e chama os modos de jogo
            Console.WriteLine("Bem-vindo ao Jogo da Velha");
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1) Jogador vs Jogador");
                Console.WriteLine("2) Jogador vs Computador");
                Console.WriteLine("0) Sair");
                Console.Write("Escolha o modo: ");
                var modeInput = Console.ReadLine();
                if (modeInput == "0") break;

                if (modeInput == "1") PlayLocal();
                else if (modeInput == "2") PlayVsAI();
                else Console.WriteLine("Opção inválida.");
            }

            Console.WriteLine("Até mais!");
        }

        private void PlayLocal()
        {
            // Modo Jogador vs Jogador: alterna turnos até vitória ou empate
            board.Reset();
            char current = 'X';
            while (true)
            {
                Console.Clear();
                ShowScores();
                board.Draw();
                Console.WriteLine($"Vez de: {current}");
                int move = ReadMove(board); // lê e valida a jogada do usuário
                board.MakeMove(move, current);

                // Verifica se o jogador atual venceu
                if (board.IsWinner(current))
                {
                    Console.Clear();
                    board.Draw();
                    Console.WriteLine($"Jogador {current} venceu!");
                    if (current == 'X') scoreX++; else scoreO++;
                    break;
                }

                // Verifica empate
                if (board.IsFull())
                {
                    Console.Clear();
                    board.Draw();
                    Console.WriteLine("Empate!");
                    draws++;
                    break;
                }

                // Troca o jogador atual
                current = (current == 'X') ? 'O' : 'X';
            }

            PauseAndContinue(); // pausa para o usuário ver o resultado
        }

        private void PlayVsAI()
        {
            // Modo Jogador vs Computador. Usuário escolhe X ou O, computador usa Minimax
            Console.Write("Você quer ser X ou O? (X joga primeiro) [X/O]: ");
            char playerSymbol = ReadSymbol();
            char aiSymbol = (playerSymbol == 'X') ? 'O' : 'X';
            bool playerStarts = (playerSymbol == 'X');

            board.Reset();
            char current = 'X';
            while (true)
            {
                Console.Clear();
                ShowScores();
                board.Draw();

                if (current == playerSymbol)
                {
                    // Jogada do humano
                    Console.WriteLine("Sua vez.");
                    int move = ReadMove(board);
                    board.MakeMove(move, playerSymbol);
                }
                else
                {
                    // Jogada do computador (IA) usando Minimax
                    Console.WriteLine("Computador jogando...");
                    int aiMove = AI.FindBestMove(board, aiSymbol, playerSymbol);
                    board.MakeMove(aiMove, aiSymbol);
                }

                // Verifica vitória ou empate
                if (board.IsWinner(current))
                {
                    Console.Clear();
                    board.Draw();
                    if (current == playerSymbol)
                    {
                        Console.WriteLine("Você venceu!");
                        if (playerSymbol == 'X') scoreX++; else scoreO++;
                    }
                    else
                    {
                        Console.WriteLine("Computador venceu!");
                        if (aiSymbol == 'X') scoreX++; else scoreO++;
                    }
                    break;
                }

                if (board.IsFull())
                {
                    Console.Clear();
                    board.Draw();
                    Console.WriteLine("Empate!");
                    draws++;
                    break;
                }

                current = (current == 'X') ? 'O' : 'X';
            }

            PauseAndContinue();
        }

        private void ShowScores()
        {
            // Exibe o placar atual da sessão
            Console.WriteLine("Placar: X = {0}   O = {1}   Empates = {2}", scoreX, scoreO, draws);
            Console.WriteLine();
        }

        private int ReadMove(Board board)
        {
            // Lê e valida a entrada do usuário, garantindo posição livre entre 1 e 9
            while (true)
            {
                Console.Write("Escolha uma posição (1-9): ");
                var input = Console.ReadLine();
                int val;
                if (!int.TryParse(input, out val) || val < 1 || val > 9)
                {
                    Console.WriteLine("Entrada inválida. Use um número entre 1 e 9.");
                    continue;
                }

                int idx = val - 1;
                if (!board.IsEmpty(idx))
                {
                    Console.WriteLine("Posição ocupada. Escolha outra.");
                    continue;
                }

                return idx;
            }
        }

        private char ReadSymbol()
        {
            // Lê o símbolo escolhido pelo usuário (X ou O) e normaliza para maiúscula
            while (true)
            {
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;
                char c = char.ToUpper(input.Trim()[0]);
                if (c == 'X' || c == 'O') return c;
                Console.Write("Escolha X ou O: ");
            }
        }

        private void PauseAndContinue()
        {
            // Pequena pausa para que o usuário veja o resultado antes de continuar
            Console.WriteLine();
            Console.Write("Pressione ENTER para continuar...");
            Console.ReadLine();
        }
    }

    class Board
    {
        private char[] cells = new char[9];

        public Board()
        {
            // Inicializa o tabuleiro com células vazias
            Reset();
        }

        public void Reset()
        {
            // Preenche todas as células com espaço (vazio)
            for (int i = 0; i < 9; i++) cells[i] = ' ';
        }

        public bool IsEmpty(int idx)
        {
            // Retorna true se a célula no índice informado estiver vazia
            return cells[idx] == ' ';
        }

        public void MakeMove(int idx, char player)
        {
            // Coloca o símbolo do jogador na posição indicada
            cells[idx] = player;
        }

        public bool IsFull()
        {
            // Retorna true se não houver células vazias
            for (int i = 0; i < 9; i++) if (cells[i] == ' ') return false;
            return true;
        }

        public bool IsWinner(char player)
        {
            // Verifica todas as combinações vencedoras (linhas, colunas, diagonais)
            return
                CheckLine(0,1,2, player) ||
                CheckLine(3,4,5, player) ||
                CheckLine(6,7,8, player) ||
                CheckLine(0,3,6, player) ||
                CheckLine(1,4,7, player) ||
                CheckLine(2,5,8, player) ||
                CheckLine(0,4,8, player) ||
                CheckLine(2,4,6, player);
        }

        private bool CheckLine(int a, int b, int c, char player)
        {
            // Verifica se os três índices informados pertencem ao mesmo jogador
            return cells[a] == player && cells[b] == player && cells[c] == player;
        }

        public List<int> AvailableMoves()
        {
            // Retorna a lista de índices (0..8) que estão vazios
            var list = new List<int>();
            for (int i = 0; i < 9; i++) if (cells[i] == ' ') list.Add(i);
            return list;
        }

        public char[] CellsCopy()
        {
            // Retorna uma cópia do array de células (usado pela IA para simular jogadas)
            var copy = new char[9];
            Array.Copy(cells, copy, 9);
            return copy;
        }

        public void Draw()
        {
            // Desenha o tabuleiro no console, mostrando números nas células vazias
            Console.WriteLine();
            for (int r = 0; r < 3; r++)
            {
                int baseIdx = r * 3;
                Console.Write(" ");
                for (int c = 0; c < 3; c++)
                {
                    int idx = baseIdx + c;
                    char ch = cells[idx];
                    if (ch == ' ') Console.Write((idx + 1).ToString()); else Console.Write(ch);
                    if (c < 2) Console.Write(" | ");
                }
                Console.WriteLine();
                if (r < 2) Console.WriteLine("---+---+---");
            }
            Console.WriteLine();
        }
    }

    static class AI
    {
        public static int FindBestMove(Board board, char aiSymbol, char humanSymbol)
        {
            // Avalia todas as jogadas possíveis e retorna a melhor segundo Minimax
            int bestScore = int.MinValue;
            int bestMove = -1;
            var moves = board.AvailableMoves();
            foreach (int m in moves)
            {
                var copy = new BoardCopy(board);
                copy.MakeMove(m, aiSymbol);
                int score = Minimax(copy, false, aiSymbol, humanSymbol);
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = m;
                }
            }
            return bestMove;
        }

        private static int Minimax(BoardCopy board, bool isMaximizing, char aiSymbol, char humanSymbol)
        {
            // Função recursiva Minimax que avalia o estado do tabuleiro:
            // retorna +10 se IA vencer, -10 se o humano vencer, 0 para empate
            if (board.IsWinner(aiSymbol)) return 10;
            if (board.IsWinner(humanSymbol)) return -10;
            if (board.IsFull()) return 0;

            if (isMaximizing)
            {
                // Turno da IA (maximizar score)
                int best = int.MinValue;
                foreach (int m in board.AvailableMoves())
                {
                    var next = new BoardCopy(board);
                    next.MakeMove(m, aiSymbol);
                    int val = Minimax(next, false, aiSymbol, humanSymbol);
                    if (val > best) best = val;
                }
                return best;
            }
            else
            {
                // Turno do humano (minimizar score)
                int best = int.MaxValue;
                foreach (int m in board.AvailableMoves())
                {
                    var next = new BoardCopy(board);
                    next.MakeMove(m, humanSymbol);
                    int val = Minimax(next, true, aiSymbol, humanSymbol);
                    if (val < best) best = val;
                }
                return best;
            }
        }

        // lightweight immutable copy wrapper used by minimax
        private class BoardCopy
        {
            private char[] cells;
            public BoardCopy(Board original)
            {
                // Cria uma cópia dos dados do tabuleiro original
                cells = original.CellsCopy();
            }

            public BoardCopy(BoardCopy other)
            {
                // Construtor de cópia para simular jogadas sem alterar o estado recebido
                cells = new char[9];
                Array.Copy(other.cells, cells, 9);
            }

            public void MakeMove(int idx, char player)
            {
                // Aplica uma jogada neste tabuleiro simulado
                cells[idx] = player;
            }

            public bool IsWinner(char player)
            {
                // Verifica vitória no tabuleiro simulado
                return
                    Check(0,1,2,player) || Check(3,4,5,player) || Check(6,7,8,player) ||
                    Check(0,3,6,player) || Check(1,4,7,player) || Check(2,5,8,player) ||
                    Check(0,4,8,player) || Check(2,4,6,player);
            }

            private bool Check(int a,int b,int c,char p)
            {
                return cells[a]==p && cells[b]==p && cells[c]==p;
            }

            public bool IsFull()
            {
                for (int i = 0; i < 9; i++) if (cells[i] == ' ') return false;
                return true;
            }

            public List<int> AvailableMoves()
            {
                var list = new List<int>();
                for (int i = 0; i < 9; i++) if (cells[i] == ' ') list.Add(i);
                return list;
            }
        }
    }
}
