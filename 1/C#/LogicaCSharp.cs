using System;

partial class Program
{
    static void Main()
    {
                                                    // 1. Entrada de Dados
        Console.Write("Digite a quantidade de horas trabalhadas por dia: ");
        double horasPorDia = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite o valor da hora trabalhada: R$ ");
        double precoHora = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite a quantidade de dias trabalhados no mês: ");
        int diasTrabalhados = Convert.ToInt32(Console.ReadLine());

                                                    // 2. Processamento (Cálculos)
        double salarioBruto   = horasPorDia * precoHora * diasTrabalhados;
        double desconto       = salarioBruto * 0.03; 
        double salarioLiquido = salarioBruto - desconto;

                                                    // 3. Saída de Dados
        Console.WriteLine("\n--- RESULTADO ---");
        
                                                    // O ":F2" formata o número para exibir sempre 2 casas decimais
        Console.WriteLine($"Salário Bruto: ----------- R$ {salarioBruto:F2}");
        Console.WriteLine($"Desconto (3%): ----------- R$ {desconto:F2}");
        Console.WriteLine($"Salário Líquido a receber: R$ {salarioLiquido:F2}");
        
                                                    // Pausa a tela para o usuário ver o resultado
        Console.ReadLine();
    }
}