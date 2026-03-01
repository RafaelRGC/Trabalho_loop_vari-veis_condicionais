int soma, i;

soma = 0;
i = 1;

while (i <= 100)
{
    Console.Write(i);

    soma += i;

    if (i < 100)
        Console.Write(" + ");
   
    i++;
}

Console.WriteLine("");
Console.WriteLine("Soma de 1 a 100: " + soma);
