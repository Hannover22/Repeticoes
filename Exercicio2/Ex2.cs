Console.WriteLine("Digite um numero: ");
int x = int.Parse(Console.ReadLine());

int contador = 1;
int contador2 = 1;
int aux;
for(int i = 0; i < x; i++)
{
    Console.WriteLine(contador);
    aux = contador;
    contador = contador + contador2;
    contador2 = aux;
}

