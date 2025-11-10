using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndTskDelegat_V21
{
    // Делегат без параметрів
    public delegate void BellHandler();

    public class Bell
    {
        public int Number { get; }

        // Три події відповідно до завдання
        public event BellHandler? Event1;
        public event BellHandler? Event2;
        public event BellHandler? Event3;

        public Bell(int number)
        {
            Number = number;
        }

        // Метод, що генерує відповідну подію
        public void RingFirst() => Event1?.Invoke();
        public void RingSecond() => Event2?.Invoke();
        public void RingThird() => Event3?.Invoke();

        // Виклик усіх трьох підряд
        public void RingAllInOrder()
        {
            Event1?.Invoke();
            Event2?.Invoke();
            Event3?.Invoke();
        }
    }
}
