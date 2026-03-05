using System;

namespace CalcMedia
{
    class calcMedia
    {
        static void Main(string[] args)
        {
            double t1, t2, t3, v1, v2, v3, minimo;
            double media = 0;

            Console.WriteLine("Calculadora de média: ");
            Console.WriteLine("A matéria conta com testes? \n[1] Sim \n[2] Não");
            int r1 = int.Parse(Console.ReadLine());
            Console.WriteLine("A matéria conta com duas ou três provas? \n[1] Duas \n[2] Três");
            int r2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite a média mínima para passar: ");
            minimo = double.Parse(Console.ReadLine());

            if (r1 == 1)
            {
                if (r2 == 1)
                {
                    Console.WriteLine("Digite a nota do seu teste 1: ");
                    t1 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota do seu teste 2: ");
                    t2 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota da sua prova 1: ");
                    v1 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota da sua prova 2: ");
                    v2 = double.Parse(Console.ReadLine());

                    media = (t1 + t2 + v1 + v2) / 2;
                }

                if (r2 == 2)
                {
                    Console.WriteLine("Digite a nota do seu teste 1: ");
                    t1 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota do seu teste 2: ");
                    t2 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota do seu teste 3: ");
                    t3 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota da sua prova 1: ");
                    v1 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota da sua prova 2: ");
                    v2 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota da sua prova 3: ");
                    v3 = double.Parse(Console.ReadLine());

                    media = (t1 + t2 + v1 + v2 + v3 + t3) / 3;
                }
            }

            if (r1 == 2)
            {
                if (r2 == 1)
                {
                    Console.WriteLine("Digite a nota da sua prova 1: ");
                    v1 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota da sua prova 2: ");
                    v2 = double.Parse(Console.ReadLine());

                    media = (v1 + v2) / 2;
                }

                if (r2 == 2)
                {
                    Console.WriteLine("Digite a nota da sua prova 1: ");
                    v1 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota da sua prova 2: ");
                    v2 = double.Parse(Console.ReadLine());
                    Console.WriteLine("Digite a nota da sua prova 3: ");
                    v3 = double.Parse(Console.ReadLine());

                    media = (v1 + v2 + v3) / 3;
                }
            }

            if (media>=minimo) {
                Console.WriteLine($"Sua média é {media} e você foi aprovado(a)!");
            }
            else
            {
                Console.WriteLine($"Sua média é {media} e você foi reprovado(a).");
            }
        }
    }
}