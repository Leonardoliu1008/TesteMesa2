using System;
using JurosCompostos;
namespace JurosCompostos
{
    class Program
    {
        static void Main()
        {
            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\n===============================");
                Console.WriteLine(" MENU - JUROS COMPOSTOS ");
                Console.WriteLine("===============================");
                Console.WriteLine("1 - Problema 1");
                Console.WriteLine("2 - Problema 2");
                Console.WriteLine("3 - Problema 3");
                Console.WriteLine("4 - Problema 4");
                Console.WriteLine("5 - Problema 5");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                string? entrada = Console.ReadLine();
                if (!int.TryParse(entrada, out opcao))
                {
                    Console.WriteLine("Digite um número válido!");
                    continue;
                }

                switch (opcao)
                {
                    case 1:
                            Problema1.Run(); 
                            break;
                    case 2: 
                            Problema2.Run(); 
                            break;
                    case 3: 
                            Problema3.Run(); 
                            break;
                    case 4: 
                            Problema4.Run(); 
                            break;
                    case 5: 
                            Problema5.Run(); 
                            break;
                    case 0: 
                            Console.WriteLine("Encerrando"); 
                            break;
                    default: 
                            Console.WriteLine("Opção inválida!"); 
                            break;
                }

            }
        }
    }
}   