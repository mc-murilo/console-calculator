namespace ConsoleCalculator;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--------Calculadora--------");

        bool executando = true;
        while (executando) // Loop para continuar operações.
        {
            Console.WriteLine("1. Soma\n2. Subtração\n3. Multiplicação\n4. Divisão\n5. Raiz Quadrada");
            Console.Write("Digite qual operação deseja realizar: ");
    
            int operacao;
            while (true) // Loop para garantir que o usuário irá digitar um valor correto.
            {
                string? valorDigitado = Console.ReadLine();
    
                if (int.TryParse(valorDigitado, out operacao) && operacao >= 1 && operacao <= 5)
                    break;
                else
                    Console.Write("Entrada inválida. Digite novamente: ");
            }

            Console.WriteLine();
            
            double numero1 = 0;
            double numero2 = 0;
            if (operacao != 5) // Se não for raiz, pede dois números. Se for, pede somente um número.
            {
                Console.Write("Digite o primeiro número: ");
                numero1 = LerNumero();
                Console.Write("Digite o segundo número: ");
                numero2 = LerNumero();

                if (operacao == 4) // Impede o divisor de ser zero.
                {
                    while (numero2 == 0)
                    {
                        Console.Write("O divisor não pode ser zero. Digite novamente: ");
                        numero2 = LerNumero();
                    }
                }
            }
            else
            {
                Console.Write("Digite o número: ");
                numero1 = LerNumero();
                while (numero1 < 0) // Garante que o número não será negativo.
                {
                    Console.Write("O número não pode ser negativo. Digite novamente: ");
                    numero1 = LerNumero();
                }
            }

            double resultado = 0;
            string mensagem = "";
            switch (operacao) // Switch para realizar as operações.
            {
                case 1:
                    resultado = numero1 + numero2;
                    mensagem = $"{numero1} mais {numero2}";
                    break;
                case 2:
                    resultado = numero1 - numero2;
                    mensagem = $"{numero1} menos {numero2}";
                    break;
                case 3:
                    resultado = numero1 * numero2;
                    mensagem = $"{numero1} multiplicado por {numero2}";
                    break;
                case 4:
                    resultado = numero1 / numero2;
                    mensagem = $"{numero1} dividido por {numero2}";
                    break;
                case 5:
                    resultado = Math.Sqrt(numero1);
                    mensagem = $"A raiz quadrada de {numero1}";
                    break;
            }

            Console.WriteLine($"\n{mensagem} é igual a {resultado}\n");

            Console.WriteLine("Deseja realizar outra operação? (s/n)");
            string deveRepetir = (Console.ReadLine() ?? "").Trim().ToLower();
            Console.WriteLine();

            if (deveRepetir != "s") // Termina o loop do sistema.
            {
                executando = false;
                Console.WriteLine("Obrigado por usar o sistema!");
            }
        }
    }

    // Método para ler e validar os números da operação.
    static double LerNumero()
    {
        while (true)
        {
            string? valorDigitado = Console.ReadLine();
            if (double.TryParse(valorDigitado, out double valor))
                return valor;
            else
                Console.Write("Entrada inválida. Digite o número novamente: ");
        }            
    }
}