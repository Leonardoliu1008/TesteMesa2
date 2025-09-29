using System;
using JurosCompostos;
namespace JurosCompostos 
{
    public static class Problema1
    {
        public static void Run()
        {
            Console.Write("Digite o Valor Presente: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal valorPresente)) { Console.WriteLine("Entrada inválida!"); return; }

            Console.Write("Digite a taxa de juros (% a.m.): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal taxaPercentual)) { Console.WriteLine("Entrada inválida!"); return; }

            Console.Write("Digite o período em meses (ex: 6): ");
            if (!int.TryParse(Console.ReadLine(), out int periodoMes)) { Console.WriteLine("Entrada inválida!"); return; }

            decimal taxaJuros = taxaPercentual / 100;
            decimal saldo = valorPresente;
            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine("Tabela de rendimento (Juros Compostos)");
            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine("Mês\tSaldo Inicial\tJuros\t\tSaldo Final");
            Console.WriteLine("-----------------------------------------------------");

            for (int mes = 1; mes <= periodoMes; mes++)
            {
                decimal juros = saldo * taxaJuros;
                decimal saldoInicial = saldo;
                saldo += juros;

                Console.WriteLine($"{mes}\t{saldoInicial:C2}\t{juros:C2}\t{saldo:C2}");
            }

            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine($"Valor Futuro após {periodoMes} meses = {saldo:C2}");
        }
    }
}