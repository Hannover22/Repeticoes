Console.WriteLine("Digite um numero: ");
int x = int.Parse(Console.ReadLine());
long aux = 1;
for (int i= 1; i <= x; i++)
{
    aux = aux * i;
}
Console.WriteLine(aux);
