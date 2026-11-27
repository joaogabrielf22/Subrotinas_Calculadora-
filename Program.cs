using System;

namespace CalculadoraSubRotinas
{
    class Program
    {
        // Rotina principal que inicia o programa
        static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                ExibirMenu();
                string opcao = Console.ReadLine();

                if (opcao == "5")
                {
                    continuar = false;
                    Console.WriteLine("Encerrando a calculadora...");
                    break;
                }

                Console.Write("Digite o primeiro número: ");
                double num1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Digite o segundo número: ");
                double num2 = Convert.ToDouble(Console.ReadLine());

                double resultado = 0;

                // Chamada das sub-rotinas conforme a escolha do usuário
                switch (opcao)
                {
                    case "1":
                        resultado = Somar(num1, num2);
                        break;
                    case "2":
                        resultado = Subtrair(num1, num2);
                        break;
                    case "3":
                        resultado = Multiplicar(num1, num2);
                        break;
                    case "4":
                        resultado = Dividir(num1, num2);
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        continue;
                }

                Console.WriteLine($"\nResultado: {resultado}");
                Console.WriteLine("\nPressione qualquer tecla para fazer outro cálculo...");
                Console.ReadKey();
            }
        }

        // --- SUB-ROTINAS ---

        // Sub-rotina sem retorno (void) apenas para exibir texto
        static void ExibirMenu()
        {
            Console.WriteLine("=== CALCULADORA ===");
            Console.WriteLine("1 - Somar");
            Console.WriteLine("2 - Subtrair");
            Console.WriteLine("3 - Multiplicar");
            Console.WriteLine("4 - Dividir");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha uma opção: ");
        }

        // Sub-rotinas com retorno (double) para realizar os cálculos
        static double Somar(double a, double b)
        {
            return a + b;
        }

        static double Subtrair(double a, double b)
        {
            return a - b;
        }

        static double Multiplicar(double a, double b)
        {
            return a * b;
        }

        static double Dividir(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Erro: Não é possível dividir por zero!");
                return 0;
            }
            return a / b;
        }
    }
}