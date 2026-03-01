int soma, contador, numero;

contador = 1;
soma = 0;

while (contador <= 5)
{
    Console.Write("Digite o " + contador + " número: " );
    numero = int.Parse(Console.ReadLine());

    soma += numero;
    contador++;
}

Console.WriteLine("A soma dos números é: "  + soma);