double numeroA, numeroB, resultado;
char op;

Console.WriteLine("Digite o primeiro número:");
numeroA = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o segundo número:");
numeroB = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a operação (+, -, *, /):");
op = char.Parse(Console.ReadLine());

resultado = 0;

if (op == '+')
{
    resultado = numeroA + numeroB;
}    
else if (op == '-') 
{
    resultado = numeroA - numeroB;
}
else if (op == '*')
{
    resultado = numeroA * numeroB;
}
    
else if (op == '/')
{
    if (numeroB != 0)
    {
        resultado = numeroA / numeroB;
    }
    else
    {
        Console.WriteLine("Erro: Divisão por zero não é permitida.");
        return;
    }
}
else 
{
    Console.WriteLine("Operação inválida.");
    return;
}

Console.WriteLine("O resultado é: " + resultado);
