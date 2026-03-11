using System;

partial class Program
{
    static void Main()
    {
        Console.Write("Digite o título superior: ");
        string tituloSuperior = Console.ReadLine();

        Console.Write("Digite o título inferior: ");
        string tituloInferior = Console.ReadLine();

        int    larguraTotal = 40;
        int    larguraInterna = larguraTotal - 2; 
        string borda = new string('=', larguraTotal);
        string linhaVazia = "|" + new string(' ', larguraInterna) + "|";

        Console.WriteLine();
        Console.WriteLine(borda);
        Console.WriteLine(linhaVazia);

        string textoSupCentralizado = tituloSuperior.PadLeft((larguraInterna + tituloSuperior.Length) / 2).PadRight(larguraInterna);
        Console.WriteLine("|" + textoSupCentralizado + "|");

        string textoInfCentralizado = tituloInferior.PadLeft((larguraInterna + tituloInferior.Length) / 2).PadRight(larguraInterna);
        Console.WriteLine("|" + textoInfCentralizado + "|");

        Console.WriteLine(linhaVazia);
        Console.WriteLine(borda);

        Console.ReadLine();
    }
}