<?php

// Entrada de Dados
echo "Digite o título superior: ";
$tituloSuperior = trim(fgets(STDIN));

echo "Digite o título inferior: ";
$tituloInferior = trim(fgets(STDIN));

// Formatação
$borda = str_repeat('|', 40);
$espaco = str_repeat(' ', 40);

echo $borda . "\n";
echo "|" . $espaco . "|\n";
echo "|" . str_pad($tituloSuperior, 40, ' ', STR_PAD_BOTH) . "|\n";
echo "|" . str_pad($tituloInferior, 40, ' ', STR_PAD_BOTH) . "|\n";
echo "|" . $espaco . "|\n";
echo $borda . "\n";

?>