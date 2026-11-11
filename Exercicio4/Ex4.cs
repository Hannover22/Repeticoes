Console.Write("Digite um numero: ");
int numero = int.Parse(Console.ReadLine());
int i;
int divisores = 0;
for(i = numero; i > 1; i--)
{
    divisores = 0;
    for(int j = 1; j <= i; j++)
    {
        if (i % j == 0)
        {
            divisores++;
        }
    }
    if(divisores == 2)
    {
        Console.WriteLine(i);
    }
}
