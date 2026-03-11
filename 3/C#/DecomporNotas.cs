using System;

partial class Program
{
    static void Main()
    {
                                        // Entrada de Dados
        int valor = LerNumero("Digite um valor inteiro: ");

                                        // Notas disponíveis
        int[] notas = { 200, 100, 50, 20, 10, 5, 2, 1 };

        Console.WriteLine($"\nValor: {valor}");

                                        // Processamento e saída
        foreach (int nota in notas)
        {
            int quantidade = valor / nota;
            valor %= nota;
            Console.WriteLine($"{quantidade} nota(s) de R$ {nota},00");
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