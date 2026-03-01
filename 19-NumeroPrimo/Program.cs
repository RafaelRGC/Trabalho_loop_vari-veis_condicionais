int numero, i;

Console.WriteLine("Digite um número: ");
numero = int.Parse(Console.ReadLine());

if (numero <= 1)
{ 
    Console.WriteLine("O número não é primo");
    return;
}
for (i = 2; i <= Math.Sqrt(numero); i++)
{     
    if (numero % i == 0)
    {
        Console.WriteLine("O número " + numero +  " não é primo");
        return;
    }
}
Console.WriteLine("O número " + numero + " é primo");
