using System;
namespace i49
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många X per grupp?");
            int xpergrupp = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Hur många O per grupp?");
            int opergrupp = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Hur många X-mönster per rad?");
            int xMönsterperradd = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Hur många O-mönster per rad?");
            int oMönsterperradd = Int32.Parse(Console.ReadLine());
            Console.WriteLine("Hur många rader?");
            int rader = Int32.Parse(Console.ReadLine());

            int xg = xMönsterperradd;
            int og = oMönsterperradd;

            int x = xg;
            int o = og;

            int st = 0;
            if(xMönsterperradd > oMönsterperradd)
            {
                st = xMönsterperradd;
            }
            else
            {
                st = oMönsterperradd;
            }
            int t = st;

            for (int i = 0; i < rader; i++)
            {
                Console.WriteLine();
                for (int j = 0; j < st; j++)
                {
                    if (x > 0)
                    {
                        for (int z = 0; z < xpergrupp; z++)
                        {
                            Console.Write("X");
                        }
                        x--;
                    }

                    Console.Write("-");
                    if (o > 0)
                    {
                        for (int k = 0; k < opergrupp; k++)
                        {
                            Console.Write("O");
                        }
                        
                        

                        


                        o--;
                    }

                   
                    if(j >= st-2)
                    {
                        Console.Write(" ");
                    }
                    else
                    {
                        Console.Write("-");
                    } 
                        
                        st--;
                }
                
                st = t;
                o = og;
                x = xg;
            }
                




            }
        }
    }
