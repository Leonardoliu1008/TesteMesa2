using System;
using JurosCompostos;
namespace JurosCompostos 
{
    public static class Problema5
    {
        public static void Run()
        {
            decimal VF = 7390.61m;
            int t = 2;

            Console.Write("Digite a taxa de juros anual (em %): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal taxaPercent)) { Console.WriteLine("Entrada inválida!"); return; }

            decimal i = taxaPercent / 100;
            decimal VP = VF / (decimal)Math.Pow((double)(1 + i), t);

            Console.WriteLine("\nCálculo do Valor Presente:");
            Console.WriteLine($"Valor Futuro (VF): {VF:C2}");
            Console.WriteLine($"Taxa de Juros (i): {taxaPercent}%");
            Console.WriteLine($"Período (t): {t} anos");
            Console.WriteLine($"Valor Presente (VP): {VP:C2}");
        }
    }
}