using System;

public class Carro
{
    private string marca;
    private int ano;
    
    public Carro(string marcaInicial, int anoInicial)
    {
        marca = marcaInicial;
        ano = anoInicial;
    }
    
    public void ExibirInfo() 
    {
        Console.WriteLine("Marca: " + marca);
        Console.WriteLine("Ano: " + ano);
    }
    
    
}

public class Program
{
    public static void Main(string[] args)
    {
        Carro meuCarro = new Carro("Fiat", 2005);
        meuCarro.ExibirInfo();
    }
}