using System;
using System.Text;

class Program
{
    static void Main()
    {
    
        Console.OutputEncoding = Encoding.UTF8;

        bool jogarNovamente = true;

        while (jogarNovamente)
        {
            IniciarJogo();

            Console.WriteLine("\nDeseja jogar novamente? (s/n)");
            string resposta = Console.ReadLine().ToLower();

            jogarNovamente = resposta == "s";
        }

        Console.WriteLine("Obrigado por jogar! 👋");
    }

    static void IniciarJogo()
    {
        Console.Clear();
        Console.Title = "Jogo de Adivinhação";

        int numeroSecreto = GerarNumeroSecreto();
        int tentativas = 0;
        bool acertou = false;

        MostrarTitulo();

        while (!acertou)
        {
            int numero = LerNumero();

            if (numero < 1 || numero > 100)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("⚠️ Digite um número ENTRE 1 e 100.");
                Console.ResetColor();
                continue;
            }

            tentativas++;

            if (numero == numeroSecreto)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n🎉 Parabéns! Você acertou em {tentativas} tentativas!");
                Console.ResetColor();
                acertou = true;
            }
            else
            {
                MostrarDica(numero, numeroSecreto);
                MostrarProximidade(numero, numeroSecreto);

                Console.WriteLine($"Tentativas até agora: {tentativas}\n");
            }
        }
    }

    static int GerarNumeroSecreto()
    {
        Random random = new Random();
        return random.Next(1, 101);
    }

    static void MostrarTitulo()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==================================");
        Console.WriteLine("        Adivinhe o Número");
        Console.WriteLine("==================================");
        Console.ResetColor();
    }

    static int LerNumero()
    {
        while (true)
        {
            Console.Write("Digite um número: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int numero))
                return numero;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("❌ Entrada inválida. Digite um número válido.");
            Console.ResetColor();
        }
    }

    static void MostrarDica(int numero, int numeroSecreto)
    {
        if (numero < numeroSecreto)
            Console.WriteLine("🔼 O número secreto é MAIOR.");
        else
            Console.WriteLine("🔽 O número secreto é MENOR.");
    }

    static void MostrarProximidade(int numero, int numeroSecreto)
    {
        int diferenca = Math.Abs(numero - numeroSecreto);

        if (diferenca <= 5)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("🔥 Muito quente!");
        }
        else if (diferenca <= 10)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("🌡️ Quente!");
        }
        else if (diferenca <= 20)
        {
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("❄️ Frio!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("🧊 Muito frio!");
        }

        Console.ResetColor();
    }
}