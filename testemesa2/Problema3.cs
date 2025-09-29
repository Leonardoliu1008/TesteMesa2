using System;
using JurosCompostos;
namespace JurosCompostos 
{    
    public static class Problema3
    {
        public static void Run()
        {
            Console.Write("Digite o Valor Presente (ex: 68): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal valorPresente)) { Console.WriteLine("Entrada inválida!"); return; }

            Console.Write("Digite a taxa de juros (% a.a., ex: 2): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal taxaPercentual)) { Console.WriteLine("Entrada inválida!"); return; }

            Console.Write("Digite o período em anos (ex: 3): ");
            if (!int.TryParse(Console.ReadLine(), out int periodoAnos)) { Console.WriteLine("Entrada inválida!"); return; }

            decimal taxaJuros = taxaPercentual / 100;
            decimal valorFuturo = valorPresente * (decimal)Math.Pow((double)(1 + taxaJuros), periodoAnos);

            Console.WriteLine("\n============================");
            Console.WriteLine("Resultado do Investimento");
            Console.WriteLine("============================");
            Console.WriteLine($"Valor Presente : {valorPresente:C2}");
            Console.WriteLine($"Taxa de Juros  : {taxaPercentual}% a.a.");
            Console.WriteLine($"Período (anos) : {periodoAnos} anos");
            Console.WriteLine($"Valor Futuro   : {valorFuturo:C2}");
        }
    }
}