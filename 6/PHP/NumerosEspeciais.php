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

function ehNumeroPerfeito($numero) {
    $soma = 0;
    for ($i = 1; $i < $numero; $i++) {
        if ($numero % $i == 0) {
            $soma += $i;
        }
    }
    return $soma == $numero;
}

                                // Entrada de Dados
$N = lerNumero("Digite um número inteiro positivo: ");

for ($i = 1; $i <= $N; $i++) {
    echo "Número: $i\n";

    if (ehNumeroPerfeito($i)) {
        echo "numero perfeito\n";
    }
    if ($i % 3 == 0) {
        echo "multiplo de 3\n";
    }
    if ($i % 5 == 0) {
        echo "multiplo de 5\n";
    }
    if (sqrt($i) == floor(sqrt($i))) {
        echo "raiz inteira\n";
    }
}

?>