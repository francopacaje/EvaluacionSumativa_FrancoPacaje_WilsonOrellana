Console.WriteLine("Ingresa el nombre del producto: ");
string producto = Console.ReadLine();
Console.WriteLine("Ingrese su nombre: ");
string nombre = Console.ReadLine();

double[] ahorros = new double[6];
double ahorrototal = 0;

for(int i = 1; i < 6; i++)
{
    Console.WriteLine("dia" + (i));
    ahorros[i] = double.Parse(Console.ReadLine());

    ahorrototal = ahorrototal + ahorros[i];
}
Console.WriteLine("El alumno " + nombre + " ahorro un total de " + ahorrototal + "$");

if( ahorrototal >= 15000)
{
    Console.WriteLine("¡FELICIDADES!  tienes lo suficiente para tu " + producto);
}
else
{
    Console.WriteLine("Sigue ahorrando ");
}
Console.ReadLine();
