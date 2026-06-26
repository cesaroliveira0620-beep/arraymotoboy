using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            double[] arrayFaturamento = new double[10];
            int opcao = 1;

            while (opcao != 0)
            {
                Console.WriteLine("Menu de Opções:");
                Console.WriteLine("1 - Registrar faturamento de uma moto");
                Console.WriteLine("2 - Mostrar faturamento e total geral");
                Console.WriteLine("3 - Calcular e mostrar comissões (10%)");
                Console.WriteLine("4 - Mostrar moto com maior faturamento");
                Console.WriteLine("0 - Sair do programa");
                Console.Write("Digite a opção desejada: ");

                opcao = int.Parse(Console.ReadLine());

                if (opcao == 1)
                {
                    Console.Write("Digite o número da moto (1 a 10): ");
                    int n = int.Parse(Console.ReadLine());

                    if (n >= 1 && n <= 10)
                    {
                        Console.Write("Digite o valor do faturamento: R$ ");
                        double v = double.Parse(Console.ReadLine());
                        arrayFaturamento[n - 1] = arrayFaturamento[n - 1] + v;
                        Console.WriteLine("Faturamento registrado com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("Número de moto inválido! Escolha de 1 a 10.");
                    }
                }

                if (opcao == 2)
                {
                    Console.WriteLine("Faturamento por Moto:");
                    double tot = 0;
                    for (int i = 0; i < 10; i++)
                    {
                        Console.Write("Moto: ");
                        Console.Write(i + 1);
                        Console.Write(" - R$ ");
                        Console.WriteLine(arrayFaturamento[i]);

                        tot = tot + arrayFaturamento[i];
                    }
                    Console.Write("Total Geral: R$ ");
                    Console.WriteLine(tot);
                }

                if (opcao == 3)
                {
                    Console.WriteLine("Comissões (10%):");
                    double totc = 0;
                    for (int i = 0; i < 10; i++)
                    {
                        double c = arrayFaturamento[i] * 0.1;

                        Console.Write("Moto: ");
                        Console.Write(i + 1);
                        Console.Write(" - Comissao: R$ ");
                        Console.WriteLine(c);

                        totc = totc + c;
                    }
                    Console.Write("Total de comissoes: R$ ");
                    Console.WriteLine(totc);
                }

                if (opcao == 4)
                {
                    double mai = arrayFaturamento[0];
                    int m = 1;

                    for (int i = 0; i < 10; i++)
                    {
                        if (arrayFaturamento[i] > mai)
                        {
                            mai = arrayFaturamento[i];
                            m = i + 1;
                        }
                    }

                    Console.WriteLine("Maior Faturamento:");
                    Console.Write("Moto com maior faturamento: ");
                    Console.Write(m);
                    Console.Write(" - R$ ");
                    Console.WriteLine(mai);
                }

                if (opcao == 0)
                {
                    Console.Write("Tem certeza que deseja sair? (Sim/Não): ");
                    string confirmacao = Console.ReadLine().ToUpper().Trim();

                    if (confirmacao == "S" || confirmacao == "SIM")
                    {
                        Console.WriteLine("Programa encerrado.");
                    }
                    else
                    {
                        opcao = -1;
                        Console.WriteLine("Operação cancelada. Voltando ao menu.");
                    }
                }
            }
        }
    }
}