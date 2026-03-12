using System;

class programa
{
    static void Main()
    {
        string[] alunos = new string[5];
        double[] notas = new double[5];

        int opcao = 0;
        int contador = 0;

        while (opcao != 4)
        {
            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1 - Cadastrar aluno");
            Console.WriteLine("2 - Listar alunos");
            Console.WriteLine("3 - Mostrar media das notas");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opcao: ");

            opcao = Convert.ToInt32(Console.ReadLine());

            switch (opcao)
            {
                case 1:

                    if (contador < 5)
                    {
                        Console.Write("Digite o nome do aluno: ");
                        alunos[contador] = Console.ReadLine();

                        Console.Write("Digite a nota do aluno: ");
                        notas[contador] = Convert.ToDouble(Console.ReadLine());

                        contador++;

                        Console.WriteLine("Aluno cadastrado.");
                    }
                    else
                    {
                        Console.WriteLine("Limite de alunos atingido");
                    }

                    break;

                case 2:

                    Console.WriteLine("Lista de alunos:");

                    for (int i = 0; i < contador; i++)
                    {
                        Console.WriteLine("Aluno: " + alunos[i] + " - Nota: " + notas[i]);
                    }

                    break;

                case 3:

                    double soma = 0;

                    for (int i = 0; i < contador; i++)
                    {
                        soma = soma + notas[i];
                    }

                    if (contador > 0)
                    {
                        double media = soma / contador;
                        Console.WriteLine("Media das notas: " + media);
                    }
                    else
                    {
                        Console.WriteLine("Nenhum aluno cadastrado");
                    }

                    break;

                case 4:

                    Console.WriteLine("Encerrando programa");
                    break;

                default:

                    Console.WriteLine("Opcao nao existe");
                    break;
            }

            Console.WriteLine();
        }
    }
}