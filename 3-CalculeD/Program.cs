int A, B, C;
double R, S, D;

Console.WriteLine("Digite o valor de A:");
A = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor de B:");
B = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor de C:");
C = int.Parse(Console.ReadLine());

R = Math.Pow(A + B, 2);
S = Math.Pow(B + C, 2); 
D = R + S;

Console.WriteLine("O valor de D é: " + D);