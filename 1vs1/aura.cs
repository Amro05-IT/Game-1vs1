using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _1vs1
{
    internal class aura
    {
        public void cho(string k)
            {
            if (k=="yes")
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("nice choice");
                Console.WriteLine("go to the game man");

            }
            else if (k=="no")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("why are u baby?");
                Console.WriteLine("go to the game and dont cry");
            }
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("wait");
            Thread.Sleep(4000);
            Console.Clear();
            Console.ResetColor();
            ui.uii2();
        }

    }


}
        
      
        

       

        

    

