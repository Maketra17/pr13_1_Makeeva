using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr13_1_Makeeva
{
    public class CustomArrayList
    {
        private ArrayList list;
        public CustomArrayList()
        {
            list = new ArrayList();
        }


        public void DobavutKoll(ICollection collection)
        {
            list.AddRange(collection);
        }
        public void VctavkaNowKoll(int index, ICollection koll)
        {
            if (index < 0 || index > list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс не в диапазона");
            }
            list.InsertRange(index, koll);
        }
        public void Ydalenue(int index, int col)
        {
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс не в диапазона");

            }
            if (col < 0 || index + col > list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(col), "ошибка колличества");
            }
            list.RemoveRange(index, col);
        }



        public void Print()
        {   Console.WriteLine($"\nКоличество элементов: {list.Count}");
            if (list.Count == 0)
            {
                Console.WriteLine("Список пуст");
                return;
            }
            for (int q = 0; q < list.Count; q++)
            {
                Console.WriteLine($"{q}: {list[q]}");
            }
        }
        public int col
        {
            get { return list.Count; }
        }
        public object this[int index]
        {
            get { return list[index]; }
            set { list[index] = value; }
        }
    }
}
