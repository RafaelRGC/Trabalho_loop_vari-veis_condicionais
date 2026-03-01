int numero;

Console.Write("Digite um número: ");
numero = int.Parse(Console.ReadLine());

Console.WriteLine("Os divisores são:");

for (int i = 1; i <= numero; i++)
{
    if (numero % i == 0)
    {
        Console.WriteLine(i);
    }
}


