using System;

namespace Calculadora
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("==========================");
                Console.WriteLine("CALCULADORA 2026");
                Console.WriteLine("==========================");

                Console.WriteLine("--------------------------------");
                Console.WriteLine("1 - Somar");
                Console.WriteLine("2 - Subtrair");
                Console.WriteLine("3 - Multiplicar");
                Console.WriteLine("4 - Dividir");
                Console.WriteLine("S - Sair");
                Console.WriteLine("--------------------------------");

                Console.Write("Informe uma Opção Válida: ");
                string opcao = Console.ReadLine();

                if (opcao == "S" || opcao == "s")
                {
                    return;
                }

                Console.Write("Informe o Primeiro Número: ");
                int primeiro = int.Parse(Console.ReadLine());

                Console.Write("Informe o Segundo Número: ");
                int segundo = int.Parse(Console.ReadLine());

                int resultado = 0;

                if (opcao == "1")
                {
                    resultado = primeiro + segundo;
                    Console.WriteLine($"O Resultado da Soma é: {resultado}");
                }
                else if (opcao == "2")
                {
                    resultado = primeiro - segundo;
                    Console.WriteLine($"O Resultado da Subtração é: {resultado}");
                }
                else if (opcao == "3")
                {
                    resultado = primeiro * segundo;
                    Console.WriteLine($"O Resultado da Multiplicação é: {resultado}");
                }
                else if (opcao == "4")
                {
                    resultado = primeiro / segundo;
                    Console.WriteLine($"O Resultado da Divisão é: {resultado}");
                }

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}