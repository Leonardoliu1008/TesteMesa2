   using System;
   
   public static class Problema2
    {
        public static void Run()
        {
            decimal valorPresente = 3800.00m;
            decimal taxaPercentual = 1.25m; // a.m.
            int meses = 6;

            decimal taxaJuros = taxaPercentual / 100;
            decimal saldo = valorPresente;

            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine("\nProblema 2: Juros Compostos");
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine("Mês\tTaxa\tSaldo Inicial\tRendimento\tSaldo Final");
            Console.WriteLine("-------------------------------------------------------------");

            for (int mes = 1; mes <= meses; mes++)
            {
                decimal saldoInicial = saldo;
                decimal rendimento = saldo * taxaJuros;
                saldo += rendimento;

                Console.WriteLine($"{mes}\t{taxaPercentual}%\t{saldoInicial:C2}\t{rendimento:C2}\t{saldo:C2}");
            }

            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine($"Valor Futuro após {meses} meses = {saldo:C2}");
        }
    }
