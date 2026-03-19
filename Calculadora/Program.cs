using System;

namespace Calculadora
{
    class Program
    {
        static void Main(string[] args)
        {

            string[] historico = new string[10];
            int contadorHistorico = 0;

            while (true)
            {
                Console.Clear();

                Console.WriteLine("================================");
                Console.WriteLine("CALCULADORA 2026");
                Console.WriteLine("================================");

                Console.WriteLine("--------------------------------");
                Console.WriteLine("1 - Somar");
                Console.WriteLine("2 - Subtrair");
                Console.WriteLine("3 - Multiplicar");
                Console.WriteLine("4 - Dividir");
                Console.WriteLine("5 - Tabuada");
                Console.WriteLine("6 - Histórico");
                Console.WriteLine("S - Sair");
                Console.WriteLine("--------------------------------");

                Console.Write("Informe uma Opção Válida: ");
                string opcao = Console.ReadLine();

                if (opcao == "S" || opcao == "s")
                {
                    return;
                }


                void SalvarHistorico(string textoOperacao)
                {
                    if (contadorHistorico < 10)
                    {
                        historico[contadorHistorico] = textoOperacao;
                        contadorHistorico++;
                    }
                    else
                    {
                        Console.WriteLine("\n Limite de atingido");
                    }
                }

                if (opcao == "6")
                {
                    Console.WriteLine("\n========== HISTÓRICO ==========");
                    if (contadorHistorico == 0)
                    {
                        Console.WriteLine("Nenhuma operação registrada.");
                    }
                    else
                    {
                        for (int i = 0; i < contadorHistorico; i++)
                        {
                            Console.WriteLine(historico[i]);
                        }
                    }
                }
                else if (opcao == "5")
                {
                    Console.Write("Informe o número para a tabuada: ");
                    int numTabuada = int.Parse(Console.ReadLine());

                    Console.WriteLine($"\n===== TABUADA DO {numTabuada} =====");
                    for (int i = 1; i <= 10; i++)
                    {
                        int resultadoTabuada = numTabuada * i;
                        string linha = $"{numTabuada} x {i} = {resultadoTabuada}";
                        Console.WriteLine(linha);

                        SalvarHistorico(linha);
                    }
                }
                else if (opcao == "1" || opcao == "2" || opcao == "3" || opcao == "4")
                {
                    Console.Write("Informe o Primeiro Número: ");
                    int primeiro = int.Parse(Console.ReadLine());

                    Console.Write("Informe o Segundo Número: ");
                    int segundo = int.Parse(Console.ReadLine());

                    int resultado = 0;
                    string strSalvar = "";

                    if (opcao == "1")
                    {
                        resultado = primeiro + segundo;
                        strSalvar = $"{primeiro} + {segundo} = {resultado}";
                        Console.WriteLine($"O Resultado da Soma é: {resultado}");
                    }
                    else if (opcao == "2")
                    {
                        resultado = primeiro - segundo;
                        strSalvar = $"{primeiro} - {segundo} = {resultado}";
                        Console.WriteLine($"O Resultado da Subtração é: {resultado}");
                    }
                    else if (opcao == "3")
                    {
                        resultado = primeiro * segundo;
                        strSalvar = $"{primeiro} * {segundo} = {resultado}";
                        Console.WriteLine($"O Resultado da Multiplicação é: {resultado}");
                    }
                    else if (opcao == "4")
                    {
                        resultado = primeiro / segundo;
                        strSalvar = $"{primeiro} / {segundo} = {resultado}";
                        Console.WriteLine($"O Resultado da Divisão é: {resultado}");
                    }

                    SalvarHistorico(strSalvar);
                }
                else
                {
                    Console.WriteLine("Opção inválida.");
                }

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}