int numero1, numero2;
int soma, subtracao, multiplicacao, divisao;

Console.Write("Digite o primeiro número: ");
numero1 = int.Parse(Console.ReadLine());

Console.Write("Digite o segundo número: ");
numero2 = int.Parse(Console.ReadLine());

soma = numero1 + numero2;
subtracao = numero1 - numero2;
multiplicacao = numero1 * numero2;
divisao = numero1 / numero2;

Console.WriteLine("A soma dos números é: " + soma);
Console.WriteLine("A subtração dos números é: " + subtracao);
Console.WriteLine("A multiplicação dos números é: " + multiplicacao);
Console.WriteLine("A divisão dos números é: " + divisao);
