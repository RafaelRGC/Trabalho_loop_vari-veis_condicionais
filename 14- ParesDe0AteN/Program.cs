int n, i;

Console.Write("Digite um número: ");
n = int.Parse(Console.ReadLine());

for (i = 0; i <= n; i++)
{
       if (i % 2 == 0)
    {
        Console.WriteLine(i);
    }
}
