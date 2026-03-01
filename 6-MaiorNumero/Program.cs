int A, B, C;
int maior;

Console.Write("Digite o valor de A: ");
A = int.Parse(Console.ReadLine());

Console.Write("Digite o valor de B: ");
B = int.Parse(Console.ReadLine());

Console.Write("Digite o valor de C: ");
C = int.Parse(Console.ReadLine());

if (A > B && A > C)
{
    maior = A;
}
else if (B > A && B > C)
{
    maior = B;
}
else
{
    maior = C;
}

Console.WriteLine("O maior valor é: " + maior);

