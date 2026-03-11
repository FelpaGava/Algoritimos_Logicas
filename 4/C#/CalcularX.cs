using System;

partial class Program
{
    static void Main()
    {
                                 // Entrada de Dados
        int A = LerNumero("Digite o valor de A: ");
        int B = LerNumero("Digite o valor de B: ");
        int C = LerNumero("Digite o valor de C: ");

                                // Verificação de solução impossível
        if (A == 0 && B == 0 && C != 1)
        {
            Console.WriteLine("Solução impossível");
        }
        else
        {
                                 // Cálculo de X
            double X = (1 - C) / (A + B);
            Console.WriteLine($"O valor de X é: {X}");
        }
    }

    static int LerNumero(string mensagem)
    {
        int numero;
        while (true)
        {
            Console.Write(mensagem);
            if (int.TryParse(Console.ReadLine(), out numero))
            {
                return numero;
            }
            Console.WriteLine("Por favor, digite um número válido.");
        }
    }
}