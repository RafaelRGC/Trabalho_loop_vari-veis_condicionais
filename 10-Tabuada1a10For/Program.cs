int numero;

Console.WriteLine("Digite um número inteiro de 1 a 10: ");
numero = int.Parse(Console.ReadLine());

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"{numero} x {i} = {numero * i}");
}