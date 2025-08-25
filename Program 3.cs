

class Terminal
{
    public void ApresentarPrograma()
    {
        Console.WriteLine("-- PROGRAMA DE TEMPERUTARA --");
    }

    public void ApresentarResposta(double temp, bool febre)
    {
        if (febre == true) //Se a varíavel for booleana, você pode eliminar o ==, podendo deixar apenas como if(febre)
            Console.WriteLine($"Sua temperatura de {temp} informa que você está com febre");
        else
            Console.WriteLine($"Sua temperatura de {temp} informa que você não está com febre");

    }
}
