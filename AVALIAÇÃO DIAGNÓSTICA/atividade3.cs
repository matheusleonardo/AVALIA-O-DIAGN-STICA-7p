using System;

class programa
{
    static void Main()
    {
        int[] nummeros = new int[10];
        int maisalto;

        for (int i = 0; i < 10; i++)
        {
            Console.Write("Digite o numero " + (i + 1) + ": ");
            nummeros[i] = Convert.ToInt32(Console.ReadLine());
        }

        maisalto = nummeros[0];

        for (int i = 1; i < 10; i++)
        {
            if (nummeros[i] > maisalto)
            {
                maisalto = nummeros[i];
            }
        }

        Console.WriteLine("O numero mais alto digitado foi: " + maisalto);
    }
}