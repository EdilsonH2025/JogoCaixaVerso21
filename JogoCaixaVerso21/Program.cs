using System;
using System.Collections.Generic;
using System.Threading;

namespace Jogo21
{
   
    class Carta
    {
        public string Classificacao { get; }
        public string Naipe { get; }

        public int Valor
        {
            get
            {
                if (Classificacao == "A") return 11;
                if (Classificacao == "J" || Classificacao == "Q" || Classificacao == "K") return 10;
                return int.Parse(Classificacao);
            }
        }

        public Carta(string classificacao, string naipe)
        {
            Classificacao = classificacao;
            Naipe = naipe;
        }

        public override string ToString() => $"{Classificacao}{Naipe}";
    }

    
    class Baralho
    {
        private List<Carta> _cartas;
        private Random _rnd = new Random();

        public Baralho()
        {
            string[] classificacoes = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
            string[] naipes = { "♠", "♥", "♦", "♣"};
            _cartas = new List<Carta>();

            foreach (var s in naipes)
                foreach (var r in classificacoes)
                    _cartas.Add(new Carta(r, s));

            Embaralhar();
        }

        public void Embaralhar()
        {
            for (int i = 0; i < _cartas.Count; i++)
            {
                int j = _rnd.Next(i, _cartas.Count);
                var tmp = _cartas[i];
                _cartas[i] = _cartas[j];
                _cartas[j] = tmp;
            }
        }

        public Carta Empate()
        {
            var Carta = _cartas[0];
            _cartas.RemoveAt(0);
            return Carta;
        }
    }

    
    class mao
    {
        private List<Carta> _cartas = new List<Carta>();

        public IReadOnlyList<Carta> Cards => _cartas.AsReadOnly();

        public void Add(Carta Carta) => _cartas.Add(Carta);

        public int Valor
        {
            get
            {
                int total = 0;
                int ContaAz = 0;

                foreach (var c in _cartas)
                {
                    total += c.Valor;
                    if (c.Classificacao == "A") ContaAz++;
                }

                while (total > 21 && ContaAz > 0)
                {
                    total -= 10;
                    ContaAz--;
                }

                return total;
            }
        }

        public bool Estourou => Valor > 21;

        public override string ToString() => string.Join(" ", _cartas);
    }

    
    class Participante
    {
        public string Name { get; }
        public mao mao { get; } = new mao();

        public Participante(string name)
        {
            Name = name;
        }

        public void DarCarta(Baralho baralho)
        {
            var carta = baralho.Empate();
            mao.Add(carta);
            Console.WriteLine($"{Name} recebeu {carta}. (Total: {mao.Valor})");
        }
    }

    
    class Computador : Participante
    {
        public Computador() : base("Computador") { }

        public void Play(Baralho baralho)
        {
            while (mao.Valor < 17)
            {
                Thread.Sleep(500);
                DarCarta(baralho);
            }
            Console.WriteLine($"Computador decide parar com {mao.Valor}.\n");
        }
    }


    class Jogo
    {
        private Baralho _baralho;
        private Participante _jogador;
        private Computador _computador;

        public void Run()
        {
            Console.Write("Digite seu nome: ");
            var nomeJogador = Console.ReadLine();
            _jogador = new Participante(string.IsNullOrWhiteSpace(nomeJogador) ? "Jogador" : nomeJogador);
            _computador = new Computador();
            _baralho = new Baralho();

            Console.Clear();
            Console.WriteLine("=== Jogo de 21 ===\n");

            
            _jogador.DarCarta(_baralho);
            _computador.DarCarta(_baralho);
            _jogador.DarCarta(_baralho);
            _computador.DarCarta(_baralho);

            
            JogadorVez();

            if (!_jogador.mao.Estourou)
            {
                Console.WriteLine("Vez do Computador...\n");
                _computador.Play(_baralho);
            }

            DetermineVencedorer();
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }

        private void JogadorVez()
        {
            while (!_jogador.mao.Estourou)
            {
                Console.WriteLine($"{_jogador.Name}, sua mão: {_jogador.mao} (Total: {_jogador.mao.Valor})");
                Console.Write("Deseja [C]ontinuar ou [P]arar? ");
                var Tecla = Console.ReadKey(true).Key;

                if (Tecla == ConsoleKey.C)
                {
                    _jogador.DarCarta(_baralho);
                    if (_jogador.mao.Estourou)
                        Console.WriteLine("\nVocê estourou! Fim de jogo.\n");
                }
                else if (Tecla == ConsoleKey.P)
                {
                    Console.WriteLine($"\nVocê decide parar com {_jogador.mao.Valor}.\n");
                    break;
                }
            }
        }

        private void DetermineVencedorer()
        {
            int jVal = _jogador.mao.Valor;
            int cVal = _computador.mao.Valor;

            Console.WriteLine($"Sua pontuação: {jVal}  |  Computador: {cVal}\n");

            if (_jogador.mao.Estourou)
                Console.WriteLine("Computador vence!");
            else if (_computador.mao.Estourou)
                Console.WriteLine("Você vence!");
            else if (jVal > cVal)
                Console.WriteLine("Você vence!");
            else if (jVal < cVal)
                Console.WriteLine("Computador vence!");
            else
                Console.WriteLine("Empate!");
        }
    }

  
    class Program
    {
        static void Main(string[] args)
        {
            new Jogo().Run();
        }
    }
}
