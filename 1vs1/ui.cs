using System;
using System.Threading;

namespace _1vs1
{

    internal class ui : Game
    {

        static aura r = new aura();
        public static void uii()
        {
            Console.WriteLine("this game to know the hero....");
            Thread.Sleep(1500);
            Console.WriteLine("if you want to be a hero challenge me....");
            Thread.Sleep(1500);
            Console.WriteLine("you cant won....");
            Thread.Sleep(1500);
            Console.WriteLine("did you need to try?");
            Thread.Sleep(1500);
            string k = Console.ReadLine();
            r.cho(k);



        }
        static Random random = new Random();
        public static void uii2()
        {
            bool a = true;
            int rp1 = 0;
            int rp2 = 0;
            while (a)
            {


                
            Console.WriteLine("_________________________");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            string[] d = Enum.GetNames(typeof(gamee));
            int t = 1;
            for (int i = 0; i < d.Length; i++)
            {

                Console.WriteLine(t + "_" + d[i]);
                t++;

            }
            Console.ResetColor();
            
            Console.WriteLine("choose:");
            string ch = Console.ReadLine();
            gamee p1 = gamee.paper;
            switch (ch)
            {

                case "1":
                case "rock":
                    {
                         p1 = gamee.rock;
                        Console.WriteLine("p1 -> rock");
                    }
                    break;
                case "2":
                case "paper":
                    {
                         p1 = gamee.paper;
                        Console.WriteLine("p1 -> paper");
                    }
                    break;
                case "3":
                case "scissors":
                    {
                         p1 = gamee.scissors;

                        Console.WriteLine("p1 -> scissors");
                    }
                    
                    break;

            }

            gamee[] gamee2 = (gamee[])Enum.GetValues(typeof(gamee));
            
            int w = random.Next(gamee2.Length);
            gamee p2 = gamee2[w];
            Console.WriteLine("p2-> " + p2);

                
                if (p1 == p2)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("draw");

                   

                }
                else if (p2 != p1)
                {
                    if (p1 == gamee.rock && p2 == gamee.paper)
                        
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("loooser");

                        rp2++;
                        
                    }
                   
                    else if (p2 == gamee.rock && p1 == gamee.paper)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("good game");
                        rp1++;

                    }
                    else if (p1 == gamee.rock && p2 == gamee.scissors)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("good game");
                        rp1++;
                        

                    }
                    else if (p2 == gamee.rock && p1 == gamee.scissors)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("looser");
                        rp2++;
                        
                    }
                    else if (p1 == gamee.paper && p2 == gamee.scissors)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("loooser");
                        rp2++;
                        
                    }
                    else if (p2 == gamee.paper && p1 == gamee.scissors)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("good game");
                        rp1++;
                        
                       
                    }

                    Console.WriteLine(rp1);
                    Console.WriteLine(rp2);

                }
                
               if (rp1==2 || rp2 ==2)
                {
                    if (rp2==2)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("loooosser mmman");
                        a=false;
                        Thread.Sleep(4000);
                    }
                    else if (rp1==2)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("gg man u are hero");
                        a =false;
                        Thread.Sleep(4000);
                    }
                    else
                    {
                        a= true;
                    }


                }

            } 
           

        }
      



    }
}
