using System;

class programa
{
    static void Main()
    {
        int opcao = 0;
       
        while (opcao != 5)
        {
            Console.WriteLine("ESCOLHA UMA OPCAO");
            Console.WriteLine("1 - Somar 2 numeros");
            Console.WriteLine("2 - Subtrair 2 numeros");
            Console.WriteLine("3 - Multiplicar 2 numeros");
            Console.WriteLine("4 - Dividir 2 numeros");
            Console.WriteLine("5 - Cancelar");
            Console.Write("Escolha um calculo: ");
           
            opcao = Convert.ToInt32(Console.ReadLine());
           
            if (opcao >= 1 && opcao <= 4)
            {
                Console.Write("Digite o primeiro numero: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
               
                Console.Write("Digite o segundo numero: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
               
                double resultado = 0;
               
                switch (opcao)
                {
                    case 1:
                        resultado = num1 + num2;
                        Console.WriteLine("Resultado: " + resultado);
                        break;
                   
                    case 2:
                        resultado = num1 - num2;
                        Console.WriteLine("Resultado: " + resultado);
                        break;
                   
                    case 3:
                        resultado = num1 * num2;
                        Console.WriteLine("Resultado: " + resultado);
                        break;
                   
                    case 4:

                        {
                            resultado = num1 / num2;
                            Console.WriteLine("resultado: " + resultado);
                        }
                        break;
                }
            }
            else if (opcao == 5)
            {
                Console.WriteLine("cancelando calculo");
            }
            else
            {
                Console.WriteLine("opcao invalida");
            }
           
            Console.WriteLine();
        }
    }
}