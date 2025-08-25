
class Termometro
{
    public double MedirTemperatura()
    {
        Console.WriteLine("\nInforme sua temperatura: ");
        double temp = Convert.ToDouble(Console.ReadLine());
        return temp;
    }

}