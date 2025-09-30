using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            void normirovat_elementy()
            {
                float high = 0;
                Console.WriteLine("Введите размер массива чисел");
                int N = Convert.ToInt16(Console.ReadLine());
                float[] mas = new float[N];
                for (int i = 0; i < N; i++)
                {
                    Console.WriteLine($"Введите значение массива под номером {i}");
                    float num = Convert.ToInt16(Console.ReadLine());
                    if (i == 0) { high = Math.Abs(mas[i]); }
                    else if (high < Math.Abs(mas[i])) { high = Math.Abs(mas[i]); };
                }
                Console.WriteLine($"наибольшее значение по модулю ={high}");
                Console.WriteLine("нормализованный массив:");
                for (int i = 0; i < N; i++) { mas[i] = mas[i] / high; Console.WriteLine($"mas[i]={mas[i]}"); }
            }
            void zammax()
            {
                Console.WriteLine("Массив из 10 рандомных элементов:");
                int[] mas = new int[10];
                Random random = new Random();
                int high = 0;
                int highi = 0;
                for (int i = 0; i > 10; i++)
                {
                    mas[i] = random.Next(0, 100);
                    Console.WriteLine(mas[i]);
                    if (i == 0) { high = mas[i]; }
                    else if (high < mas[i]) { high = mas[i]; highi = i; };
                }
                Console.WriteLine($"максимальное число ={high}");
                Console.WriteLine("введите число для замены.");
                int zamena = Convert.ToInt16(Console.ReadLine());
                mas[highi] = zamena;
                Console.WriteLine("массив:");
                for (int i = 0; i > 10; i++)
                {

                    Console.WriteLine($"mas[i]={mas[i]}");


                }
            }
            void knprost()
            {
                Console.WriteLine("Введите количество простых чисел - K.");
                int K = Convert.ToInt16(Console.ReadLine());
                int[] mas = new int[K];
                
            }
                Console.WriteLine("Введите пункт задания.");
                int choice = Convert.ToInt16(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        normirovat_elementy();
                        break;

                    case 2:
                        break;
                    zammax();
                    case 3:
                        knprost();
                    break;
                    
                    case 4:
                        break;

                    case 5:
                        break;

                    case 6:
                        break;
                }
            }
        }
    
}
