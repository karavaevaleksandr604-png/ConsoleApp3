using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class Box
    {
        public float x;
        public float y;
        public float z;

        public void Show()
        {
            Console.WriteLine($"Данные о коробке:");
            Console.WriteLine($" Ширина: {x}");
            Console.WriteLine($" Высота: {y}");
            Console.WriteLine($" Длина: {z}");
        }
        public float Volume()
        { return x * y * z; }

    }
    class Program
    { 
        static void Main(string[] args)
        {
            Box myBox = new Box();
            myBox.x = 2;
            myBox.y = 3;
            myBox.z = 5;

            myBox.Show();

            float volume = myBox.Volume();
            Console.WriteLine($"ОбЪем коробки: {volume}");
        }
    }
}
