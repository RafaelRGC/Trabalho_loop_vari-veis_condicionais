int i, soma, idade;
double media;
soma = 0;

for (i = 1; i <= 5; i++)
{
    Console.Write("Digite a " + i + " idade: ");
    idade = int.Parse(Console.ReadLine());
    soma += idade;
}

media = soma / 5.0;
Console.WriteLine("A média das idades é: " + media);