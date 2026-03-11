using System;
using System.Text.RegularExpressions;

partial class Program
{
    static void Main()
    {
        Console.Write("Digite a placa: ");
        string placa = Console.ReadLine();

        if (ValidarPlaca(placa))
        {
            if (placa.Length == 7 && char.IsDigit(placa[3]))
            {
                Console.WriteLine("Padrão: Brasil");
                Console.WriteLine($"Correspondente: {placa.Substring(0, 3)}1{placa.Substring(4)}");
            }
            else if (placa.Length == 7 && char.IsLetter(placa[3]))
            {
                Console.WriteLine("Padrão: Mercosul");
                Console.WriteLine($"Correspondente: {placa.Substring(0, 3)}{placa[4]}{placa.Substring(5)}");
            }
        }
        else
        {
            Console.WriteLine("Formato inválido");
        }
    }

    static bool ValidarPlaca(string placa)
    {
        return Regex.IsMatch(placa, "^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$");
    }
}