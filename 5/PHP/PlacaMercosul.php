<?php

function validarPlaca($placa) {
    return preg_match('/^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$/', $placa);
}

// Entrada de Dados
echo "Digite a placa: ";
$placa = trim(fgets(STDIN));

if (validarPlaca($placa)) {
    if (ctype_digit($placa[3])) {
        echo "Padrão: Brasil\n";
        echo "Correspondente: " . substr($placa, 0, 3) . "1" . substr($placa, 4) . "\n";
    } elseif (ctype_alpha($placa[3])) {
        echo "Padrão: Mercosul\n";
        echo "Correspondente: " . substr($placa, 0, 3) . $placa[4] . substr($placa, 5) . "\n";
    }
} else {
    echo "Formato inválido\n";
}

?>