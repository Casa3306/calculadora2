
using System.ComponentModel.Design;

Console.WriteLine("Digite um numero:");
string numerotexto1 = Console.ReadLine();
int num1 = Convert.ToInt32(numerotexto1);
Console.WriteLine("agora digite outro numero:");
string numerotexto2 = Console.ReadLine();
int num2 = Convert.ToInt32(numerotexto2);
Console.WriteLine("Coloque uma operação:");
string operacao = Console.ReadLine();
if (operacao == "+")
{
    Console.WriteLine(num1 + num2);
}
else if (operacao == "*")
{
    Console.WriteLine(num1 * num2);
}
else if (operacao == "-")
{
    Console.WriteLine(num1 - num2);
}
else if (operacao == "/")
{
    int resto = num1 % num2;
    Console.WriteLine(num1 / num2);
    if (resto == 0)
    {
        Console.WriteLine("Nao tem resto");
    }
    else 
    {
        Console.WriteLine("resto é " + resto);
    }
    if (num2 > num1)
    {
        Console.WriteLine("nao tem como dividir ");
    }
}
