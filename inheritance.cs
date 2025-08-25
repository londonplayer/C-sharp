using System;

public class Veiculo
{
    public virtual void Mover()
    {
        Console.WriteLine("Veiculo em movimento...");
    }
}

public class Carro : Veiculo
{
    public override void Mover()
    {
        Console.WriteLine("Carro em movimento...");
    }
}

public class Bicicleta : Veiculo
{
    public override void Mover()
    {
        Console.WriteLine("Bicicleta em movimento...");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Veiculo meuVeiculo = new Veiculo();
        meuVeiculo.Mover();
    }
}