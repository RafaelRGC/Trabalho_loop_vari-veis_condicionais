int pares, impares;
int num, i;

pares = 0;
impares = 0;

for (i = 1; i <= 10; i++)
{
    Console.Write("Digite o " + i + "º número: ");
    num = int.Parse(Console.ReadLine());

 if (num % 2 == 0)
    {
        pares++;
    }
    else
    {
        impares++;
    }
}

Console.WriteLine("Pares: " + pares);
Console.WriteLine("Ímpares: " + impares);
