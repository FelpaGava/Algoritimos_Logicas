<?php

            // Entrada de Dados
echo "Digite o valor de A: ";
$A = (int) fgets(STDIN);

echo "Digite o valor de B: ";
$B = (int) fgets(STDIN);

echo "Digite o valor de C: ";
$C = (int) fgets(STDIN);

echo "Digite o valor de D: ";
$D = (int) fgets(STDIN);

            // Verificação das condições
if ($B > $C && $D > $A && ($C + $D) > ($A + $B) && $C > 0 && $D > 0 && $A % 2 == 0) {
    echo "Valores aceitos\n";
} else {
    echo "Valores não aceitos\n";
}

?>