using System;
using JurosCompostos;
namespace JurosCompostos 
{
    public static class Problema4
    {
        public static void Run()
        {
            Console.Write("Digite o Valor Presente (ex: 2000): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal valorPresente)) { Console.WriteLine("Entrada inválida!"); return; }

            Console.Write("Digite a taxa de juros (% a.m., ex: 2): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal taxaPercentual)) { Console.WriteLine("Entrada inválida!"); return; }

            Console.Write("Digite o período em meses (ex: 6): ");
            if (!int.TryParse(Console.ReadLine(), out int periodoMeses)) { Console.WriteLine("Entrada inválida!"); return; }

            Console.Write("Digite o valor do resgate no 5º mês (ex: 1000): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal resgate)) { Console.WriteLine("Entrada inválida!"); return; }

            decimal taxaJuros = taxaPercentual / 100;
            decimal saldo = valorPresente;
            
            Console.WriteLine("-----------------------------------------------------------------------------------");
            Console.WriteLine("\nTabela de Iteração com Resgate no 5º mês");
            Console.WriteLine("-----------------------------------------------------------------------------------");
            Console.WriteLine("Mês\tSaldo Inicial\tTaxa\tRendimento\tSaldo Final\tResgate");
            Console.WriteLine("-----------------------------------------------------------------------------------");

            for (int mes = 1; mes <= periodoMeses; mes++)
            {
                decimal saldoInicial = saldo;
                decimal rendimento = saldoInicial * taxaJuros;
                saldo += rendimento;
                decimal saldoFinal = saldo;

                if (mes == 5)
                {
                    saldoFinal -= resgate;
                    saldo = saldoFinal;
                    Console.WriteLine($"{mes}\t{saldoInicial:C2}\t{taxaPercentual}%\t{rendimento:C2}\t{saldo:C2}\t{resgate:C2}");
                }
                else
                {
                    Console.WriteLine($"{mes}\t{saldoInicial:C2}\t{taxaPercentual}%\t{rendimento:C2}\t{saldo:C2}\t-");
                }
            }

            Console.WriteLine("-----------------------------------------------------------------------------------");
            Console.WriteLine($"Saldo final após {periodoMeses} meses = {saldo:C2}");
        }
    }
}