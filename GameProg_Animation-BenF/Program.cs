using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace GameProg_Animation_BenF
{
    internal class Program
    {
        //generate color
        static void RandomColor()
        {
            Random r = new Random();
            int randomcolornum = r.Next(0, 7);
            if(randomcolornum == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }

            else if(randomcolornum == 2)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
            }

            else if (randomcolornum == 3)
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }

            else if (randomcolornum == 4)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
            }

            else if (randomcolornum == 5)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }

            else if (randomcolornum == 6)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }

            else if (randomcolornum == 7)
            {
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
            }
        }

        //spawner
        static void BallSpawn()
        {
            Random r = new Random();
            int randomNumber = r.Next(0, 120);

            
            for (int i = 0; i < 30; i++)
            {
                RandomColor();
                Console.CursorVisible = false;
                Console.SetCursorPosition(randomNumber, i);
                Console.Write("o");

                if (i > 0)
                {
                    Console.SetCursorPosition(randomNumber, i - 1);
                    Console.Write(" ");
                }

                Thread.Sleep(5);

                if (i == 29)
                {
                    for (int k = 29; k > 13; k--)
                    {
                        Console.SetCursorPosition(randomNumber, k);

                        Console.Write("o");

                        if (k < 29)
                        {
                            Console.SetCursorPosition(randomNumber, k + 1);
                            Console.Write(" ");
                        }

                        Thread.Sleep(5);
                    }
                }
            }

            

        }

        static void Main(string[] args)
        {
            while (true)
            {
                BallSpawn();
            }
                

        }

    }

}
