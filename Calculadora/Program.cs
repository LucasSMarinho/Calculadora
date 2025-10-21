double Adição(double n1, double n2)
{
    return n1 + n2;
}
;

double Subtração(double n1, double n2)
{
    return n1 - n2;
}
;

double Multiplicação(double n1, double n2)
{
    if (n1 != 0 || n2 != 0)
    {
        return n1 * n2;
    }
    else
    {
        return 0;
    }
}
;

double Divisão(double n1, double n2)
{
    return n1 / n2;
}
;
double resultado;
int opção = 0;

Console.Clear();
Console.WriteLine("----------------------------------------------------------------");
Console.WriteLine("======================== calculadora C# ========================");
Console.WriteLine("----------------------------------------------------------------");
Console.WriteLine();

do
{
    Console.WriteLine("Escolha uma opção do menu abaixo");
    Console.WriteLine("----------------------------------------------------------------");
    Console.WriteLine("1 - Adição");
    Console.WriteLine("2 - Subtração");
    Console.WriteLine("3 - Multiplicação");
    Console.WriteLine("4 - Divisão");
    Console.WriteLine("0 - Sair");
    Console.WriteLine("----------------------------------------------------------------");
    opção = int.Parse(Console.ReadLine());
    Console.WriteLine("----------------------------------------------------------------");

    if (opção != 0)
    {
        Console.WriteLine("----------------------------------------------------------------");
        Console.WriteLine("Porfavor digite o primeiro numero");
        double valor1 = double.Parse(Console.ReadLine());
        Console.WriteLine("----------------------------------------------------------------");
        Console.WriteLine();

        Console.WriteLine("----------------------------------------------------------------");
        Console.WriteLine("Porfavor digite o primeiro numero");
        double valor2 = double.Parse(Console.ReadLine());
        Console.WriteLine("----------------------------------------------------------------");
        Console.WriteLine();



        Console.WriteLine();

        switch (opção)
        {

            case 1:
                resultado = Adição(valor1, valor2);
                Console.WriteLine($"O resultado da sua conta é {resultado}");
                break;

            case 2:
                resultado = Subtração(valor1, valor2);
                Console.WriteLine($"O resultado da sua conta é {resultado}");
                break;

            case 3:
                resultado = Multiplicação(valor1, valor2);
                Console.WriteLine($"O resultado da sua conta é {resultado}");
                break;

            case 4:
                resultado = Divisão(valor1, valor2);
                Console.WriteLine($"O resultado da sua conta é {resultado}");
                break;

            case 0:

                opção = 0;
                break;

            default:
                Console.WriteLine("Sinto muito imagino que vc digitou um número invalido");
                break;
        }

        Console.WriteLine("precione qualquer tecla para continuar");
        Console.ReadLine();
    }
} while (opção != 0);