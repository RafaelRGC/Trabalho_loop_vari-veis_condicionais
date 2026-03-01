int numero;
long fatorial;
// Fui procurar para que serve o long e descobri que ele é para números muito grande, pois o int quando digitava um numero acima de 13 ele dava erro.

Console.WriteLine("Digite um número para calcular o fatorial: ");
numero = int.Parse(Console.ReadLine());

fatorial = 1;

for (int i = 1; i <= numero; i++)
{
    fatorial *= i;
    Console.WriteLine(+ numero + "! = " + fatorial);
}

Console.WriteLine("Fatorial final de " + numero + " é: " + fatorial);

