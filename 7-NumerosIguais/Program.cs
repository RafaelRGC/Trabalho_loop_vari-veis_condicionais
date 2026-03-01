int A, B;

Console.WriteLine("Digite o primeiro número:");
A = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o segundo número:");
B = int.Parse(Console.ReadLine());

if (A == B)
    Console.WriteLine("Os números são iguais.");
else if (A > B)
    Console.WriteLine("O maior número é o primeiro: " + A );
else
    Console.WriteLine("O maior número é o segundo: " + B);