using System;

class programa
{
    static void Main()
    {
        int primeiroNum;
        int segundoNum;

        Console.Write("Digite o numero inicial: ");
        primeiroNum = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o numero final: ");
        segundoNum = Convert.ToInt32(Console.ReadLine());

        if (primeiroNum < segundoNum)
        {
            Console.WriteLine("Numeros no intervalo:");

            int i = primeiroNum;

            while (i <= segundoNum)
            {
                Console.WriteLine(i);
                i++;
            }
        }
        else
        {
            Console.WriteLine("Erro: o numero inicial deve ser menor que o numero final.");
        }
    }
}