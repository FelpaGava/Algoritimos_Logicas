<?php

function lerNumero($mensagem) {
    while (true) {
        echo $mensagem;
        $input = trim(fgets(STDIN));
        if (is_numeric($input) && ctype_digit($input)) {
            return (int) $input;
        }
        echo "Por favor, digite um número válido.\n";
    }
}

                        // Entrada de Dados
$A = lerNumero("Digite o valor de A: ");
$B = lerNumero("Digite o valor de B: ");
$C = lerNumero("Digite o valor de C: ");

                        // Verificação de solução impossível
if ($A == 0 && $B == 0 && $C != 1) {
    echo "Solução impossível\n";
} else {
                        // Cálculo de X
    $X = (1 - $C) / ($A + $B);
    echo "O valor de X é: $X\n";
}

?>