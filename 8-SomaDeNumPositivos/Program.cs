int A, B, C, soma;

Console.WriteLine("Digite o primeiro número: ");
A = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o segundo número: ");
B = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o terceiro número: ");
C = int.Parse(Console.ReadLine());

soma = A + B + C;

if (A > 0 && B > 0 && C > 0)
{
    Console.WriteLine("A soma dos números é: " + soma);
}
else
{
    Console.WriteLine("Todos os numeros devem ser positivos para calcular a soma.");
}