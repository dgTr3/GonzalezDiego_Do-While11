Console.WriteLine("5 números y sumarlos");
int contador = 1;
int suma = 0;
do
{
    Console.WriteLine("Ingrese un número");
    int numero = int.Parse(Console.ReadLine());
    suma += numero;
    contador++;
} while (contador <= 5);
Console.WriteLine("Suma total: " + suma);