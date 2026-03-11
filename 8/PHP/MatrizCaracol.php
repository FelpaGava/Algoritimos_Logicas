<?php

function lerNumero($mensagem) {
    while (true) {
        echo $mensagem;
        $input = trim(fgets(STDIN));
        if (is_numeric($input) && ctype_digit($input) && (int)$input > 0) {
            return (int)$input;
        }
        echo "Por favor, digite um número inteiro positivo válido.\n";
    }
}

function preencherMatrizCaracol($N) {
    $matriz = array_fill(0, $N, array_fill(0, $N, 0));
    $valor = 1;
    $inicio = 0;
    $fim = $N - 1;

    while ($inicio <= $fim) {
        for ($i = $inicio; $i <= $fim; $i++) $matriz[$inicio][$i] = $valor++;
        for ($i = $inicio + 1; $i <= $fim; $i++) $matriz[$i][$fim] = $valor++;
        for ($i = $fim - 1; $i >= $inicio; $i--) $matriz[$fim][$i] = $valor++;
        for ($i = $fim - 1; $i > $inicio; $i--) $matriz[$i][$inicio] = $valor++;

        $inicio++;
        $fim--;
    }

    return $matriz;
}

function imprimirMatriz($matriz, $N) {
    for ($i = 0; $i < $N; $i++) {
        for ($j = 0; $j < $N; $j++) {
            echo str_pad($matriz[$i][$j], 4, ' ', STR_PAD_LEFT);
        }
        echo "\n";
    }
}

                                        // Entrada de Dados
$N = lerNumero("Digite o tamanho da matriz quadrada (N): ");
$matriz = preencherMatrizCaracol($N);
imprimirMatriz($matriz, $N);

?>