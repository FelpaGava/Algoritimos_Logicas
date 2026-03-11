<?php

                    // Entrada de Dados
echo "Digite um valor inteiro: ";
$valor = (int) fgets(STDIN);

                    // Notas disponíveis
$notas = [200, 100, 50, 20, 10, 5, 2, 1];

echo "\nValor: $valor\n";

                    // Processamento e saída
foreach ($notas as $nota) {
    $quantidade = intdiv($valor, $nota);
    $valor %= $nota;
    echo "$quantidade nota(s) de R$ $nota,00\n";
}

?>