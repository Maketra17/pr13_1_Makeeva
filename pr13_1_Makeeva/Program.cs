using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr13_1_Makeeva
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList list = new ArrayList();

            list.Add(1);
            list.Add(0.5);
            list.Add("wjdcouwbcu");
            list.Add(false);
            list.Add("kwdefwfc");

            Console.WriteLine("Исходный список:");
            for (int q = 0; q < list.Count; q++)
            {
                Console.WriteLine($"[{q}] : {list[q]}");
            }


            ArrayList newCollection = new ArrayList();
            newCollection.Add("rklkgn");
            newCollection.Add(67);
            newCollection.Add(26543456788.99);
            newCollection.Add(true);

            Console.Write("\nВведите индекс n1: ");
            int n1 = int.Parse(Console.ReadLine());
            list.InsertRange(n1, newCollection);

            Console.WriteLine($"\nСписок после вставки:");
            for (int q = 0; q < list.Count; q++)
            {
                Console.WriteLine($"[{q}] : {list[q]}");
            }

            int n = n1 / 2;
            Console.Write("\nВведите количество элементов k: ");
            int k = int.Parse(Console.ReadLine());

            list.RemoveRange(n, k);

            Console.WriteLine($"\nСписок после удаления:");
            for (int q = 0; q < list.Count; q++)
            {
                Console.WriteLine($"[{q}] : {list[q]}");
            }

            Console.ReadLine();
        }
    }
}
