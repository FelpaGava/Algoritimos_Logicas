using System;

partial class Program
{
    static void Main()
    {
        int N = LerNumero("Digite um número inteiro positivo: ");

        for (int i = 1; i <= N; i++)
        {
            string mensagens = "";

            if (EhNumeroPerfeito(i)) {
                mensagens += "numero perfeito";
            }
            if (i % 3 == 0) {
                if (!string.IsNullOrEmpty(mensagens)) mensagens += ", ";
                mensagens += "multiplo de 3";
            }
            if (i % 5 == 0) {
                if (!string.IsNullOrEmpty(mensagens)) mensagens += ", ";
                mensagens += "multiplo de 5";
            }
            if (Math.Sqrt(i) % 1 == 0) {
                if (!string.IsNullOrEmpty(mensagens)) mensagens += ", ";
                mensagens += "raiz inteira";
            }

            if (mensagens.EndsWith(", ")) {
                mensagens = mensagens.Substring(0, mensagens.Length - 2);
            }

            Console.WriteLine($"Número: {i} - {mensagens}");
        }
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

    static bool EhNumeroPerfeito(int numero)
    {
        int soma = 0;
        for (int i = 1; i < numero; i++)
        {
            if (numero % i == 0)
            {
                soma += i;
            }
        }
        return soma == numero;
    }
}