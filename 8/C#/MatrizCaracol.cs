using System;

partial class Program
{
    static void Main()
    {
        int N = LerNumero("Digite o tamanho da matriz quadrada (N): ");
        int[,] matriz = new int[N, N];

        PreencherMatrizCaracol(matriz, N);
        ImprimirMatriz(matriz, N);
    }

    static int LerNumero(string mensagem)
    {
        int numero;
        while (true)
        {
            Console.Write(mensagem);
            if (int.TryParse(Console.ReadLine(), out numero) && numero > 0)
            {
                return numero;
            }
            Console.WriteLine("Por favor, digite um número inteiro positivo válido.");
        }
    }

    static void PreencherMatrizCaracol(int[,] matriz, int N)
    {
        int valor = 1;
        int inicio = 0, fim = N - 1;

        while (inicio <= fim)
        {
            for (int i = inicio; i <= fim; i++) matriz[inicio, i] = valor++;
            for (int i = inicio + 1; i <= fim; i++) matriz[i, fim] = valor++;
            for (int i = fim - 1; i >= inicio; i--) matriz[fim, i] = valor++;
            for (int i = fim - 1; i > inicio; i--) matriz[i, inicio] = valor++;

            inicio++;
            fim--;
        }
    }

    static void ImprimirMatriz(int[,] matriz, int N)
    {
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                Console.Write(matriz[i, j].ToString().PadLeft(4));
            }
            Console.WriteLine();
        }
    }
}