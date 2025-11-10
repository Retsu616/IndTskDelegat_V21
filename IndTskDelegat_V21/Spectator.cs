using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndTskDelegat_V21
{
    public class Spectator
    {
        public string Name { get; }

        public Spectator(string name) => Name = name;

        public void OnFirstBell()
        {
            Console.WriteLine($"Глядач {Name} зайшов у театр");
        }

        public void OnSecondBell()
        {
            Console.WriteLine($"Глядач {Name} здає одяг у гардероб");
        }

        public void OnThirdBell()
        {
            Console.WriteLine($"Глядач {Name} зайшов до зали");
        }
    }
}
