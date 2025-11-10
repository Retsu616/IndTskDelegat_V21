using IndTskDelegat_V21;
using System;

namespace IndTskDelegat_V21
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Створюємо актора і глядача
            Actor actor = new Actor("Олексій");
            Spectator spectator = new Spectator("Ірина");

            // 1-й дзвінок
            Bell bell1 = new Bell(1);
            // підписка на події
            bell1.Event1 += actor.OnFirstBell;
            bell1.Event1 += spectator.OnFirstBell;

            Console.WriteLine("Виклик першого дзвінка. Увага!");
            bell1.RingFirst();

            // 2-й дзвінок
            Bell bell2 = new Bell(2);
            bell2.Event2 += actor.OnSecondBell;
            bell2.Event2 += spectator.OnSecondBell;

            Console.WriteLine("\nВиклик другого дзвінка. Приготується!");
            bell2.RingSecond();

            // 3-й дзвінок
            Bell bell3 = new Bell(3);
            bell3.Event3 += actor.OnThirdBell;
            bell3.Event3 += spectator.OnThirdBell;

            Console.WriteLine("\nВиклик третього дзвінка. Вистава починається!");
            bell3.RingThird();

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}
