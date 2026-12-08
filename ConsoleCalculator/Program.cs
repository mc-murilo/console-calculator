namespace ConsoleCalculator;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--------Calculadora--------");

        Console.WriteLine("Digite qual operação deseja realizar: ");
        Console.WriteLine("1. Soma\n2. Subtração\n3. Multiplicação\n4. Divisão\n5. Raiz");

        // Loop para garantir que o usuário irá digitar um valor correto.
        int operacao = 0;
        while (true)
        {
        string? valorDigitado = Console.ReadLine();

            if (int.TryParse(valorDigitado, out operacao) && operacao >= 1 && operacao <= 5)
                break;
            else
                Console.WriteLine("Entrada inválida. Tente novamente.\n");
        }

        string? numero1 = null;
        string? numero2 = null;

        // Se não for raiz, pede dois números. Se for, pede somente um número.
        if (operacao != 5)
        {
            Console.Write("Digite o primeiro número: ");
            numero1 = Console.ReadLine();
            Console.Write("Digite o segundo número: ");
            numero2 = Console.ReadLine();
        }
        else
        {
            Console.Write("Digite o número: ");
            numero1 = Console.ReadLine();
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
}