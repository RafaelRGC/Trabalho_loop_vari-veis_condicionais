double x1, x2, y1, y2, distancia;

Console.WriteLine("Digite x1:");
x1 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite y1:");
y1 = double.Parse(Console.ReadLine());  

Console.WriteLine("Digite x2:");
x2 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite y2:");
y2 = double.Parse(Console.ReadLine());

distancia = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));

Console.WriteLine("A distância entre os pontos é: " + distancia);