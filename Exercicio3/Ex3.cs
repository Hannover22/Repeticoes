Console.WriteLine("Digite um numero: ");
int x = int.Parse(Console.ReadLine());

int aux = x;
if(x % 2 == 1)
{
    aux = x - 1;
}

while(aux >= 0)
{
    Console.WriteLine(aux);
    aux -= 2;
}

aux = 1;

while(aux <= x)
{
    Console.WriteLine(aux);
    aux += 2;
}