namespace ConsoleCalculator;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--------Calculadora--------");

        Console.WriteLine("1. Soma\n2. Subtração\n3. Multiplicação\n4. Divisão\n5. Raiz");
        Console.Write("Digite qual operação deseja realizar: ");

        // Loop para garantir que o usuário irá digitar um valor correto.
        int operacao = 0;
        while (true)
        {
        string? valorDigitado = Console.ReadLine();

            if (int.TryParse(valorDigitado, out operacao) && operacao >= 1 && operacao <= 5)
                break;
            else
                Console.Write("Entrada inválida. Digite novamente: ");
        }

        Console.WriteLine("");

        // Se não for raiz, pede dois números. Se for, pede somente um número.
        double numero1 = 0;
        double numero2 = 0;
        if (operacao != 5)
        {
            Console.Write("Digite o primeiro número: ");
            numero1 = LerNumero();
            Console.Write("Digite o segundo número: ");
            numero2 = LerNumero();
        }
        else
        {
            Console.Write("Digite o número: ");
            numero1 = LerNumero();
        }

        double resultado = 0;
        switch (operacao)
        {
            case 1:
                break;
            case 2:
                break;
            case 3:
                break;
            case 4:
                break;
            case 5:
                break;
        }

    }

    // Método para ler e validar os números da operação.
    static double LerNumero()
    {
        while (true)
        {
            string? valorDigitado = Console.ReadLine();
            if (double.TryParse(valorDigitado, out double valor))
            {
                return valor;
            }
            else
            {
                Console.Write("Entrada inválida. Digite o número novamente: ");
            }
        }            
    }
}