double numero, dobro, triplo, raizq;

Console.Write("Digite um número: ");
numero = double.Parse(Console.ReadLine());

dobro = numero * 2;
triplo = numero * 3;
raizq = Math.Sqrt(numero);

Console.WriteLine("O dobro do número é: " + dobro);
Console.WriteLine("O triplo do número é: " + triplo);
Console.WriteLine("A raiz quadrada do número é: " + raizq);
