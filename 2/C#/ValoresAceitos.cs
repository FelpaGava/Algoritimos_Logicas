using System;

partial class Program
{
    static void Main()
    {
                                // Entrada de Dados
        int A = LerNumero("Digite o valor de A: ");
        int B = LerNumero("Digite o valor de B: ");
        int C = LerNumero("Digite o valor de C: ");
        int D = LerNumero("Digite o valor de D: ");

                                // Verificação das condições
        if (B > C && D > A && (C + D) > (A + B) && C > 0 && D > 0 && A % 2 == 0)
        {
            Console.WriteLine("Valores aceitos");
        }
        else
        {
            Console.WriteLine("Valores não aceitos");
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