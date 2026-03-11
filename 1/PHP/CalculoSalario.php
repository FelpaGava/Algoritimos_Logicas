<?php

                                        // Entrada de Dados
echo "Digite a quantidade de horas trabalhadas por dia: ";
$horasPorDia = (float) fgets(STDIN);

echo "Digite o valor da hora trabalhada: R$ ";
$precoHora = (float) fgets(STDIN);

echo "Digite a quantidade de dias trabalhados no mês: ";
$diasTrabalhados = (int) fgets(STDIN);

                                        // Processamento (Cálculos)
$salarioBruto = $horasPorDia * $precoHora * $diasTrabalhados;
$desconto = $salarioBruto * 0.03;
$salarioLiquido = $salarioBruto - $desconto;

                                        // Saída de Dados
echo "\n--- RESULTADO ---\n";
echo "Salário Bruto: ----------- R$ " . number_format($salarioBruto, 2, ',', '.') . "\n";
echo "Desconto (3%): ----------- R$ " . number_format($desconto, 2, ',', '.') . "\n";
echo "Salário Líquido a receber: R$ " . number_format($salarioLiquido, 2, ',', '.') . "\n";
?>