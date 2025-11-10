using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndTskDelegat_V21
{
    public class Actor
    {
        public string Name { get; }

        public Actor(string name) => Name = name;

        public void OnFirstBell()
        {
            Console.WriteLine($"Актор {Name} гримується");
        }

        public void OnSecondBell()
        {
            Console.WriteLine($"Актор {Name} підготувався");
        }

        public void OnThirdBell()
        {
            Console.WriteLine($"Актор {Name} на сцену");
        }
    }
}
