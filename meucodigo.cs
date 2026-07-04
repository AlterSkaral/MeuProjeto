using System;
using System.Runtime.Serialization;
// alterando o arquivo

public class Progam
{
    static void Main(string[] args)
    {
        int numInteiro = 0; 
        Console.WriteLine("Digite sua idade");
        byte pessoaIdade = byte.Parse(Console.ReadLine());
        if (pessoaIdade >= 18)
        {
            Console.WriteLine("Ja pode ser preso");
        }
        else
        {
            Console.WriteLine("Go, do a crime");
        }
        
        Console.Clear();

        do
        
        {
            Console.WriteLine("Digite um numero");
            numInteiro = int.Parse(Console.ReadLine());
        } 
        
        while (numInteiro != 0);


        Console.Clear() ;


        Console.WriteLine("Digite um numero para que seja exibida a tabuada");
        int numTabuada = int.Parse(Console.ReadLine());

        for (int count = 1; count <= 10; count++)
        {
            Console.WriteLine(numTabuada * count);
        }


        Console.Clear();


        
        
            
               
        

       
        

    }
}