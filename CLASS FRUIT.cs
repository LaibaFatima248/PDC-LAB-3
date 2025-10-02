using System;
using System.Threading;

class Fruit
{
    static void Task1()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine("loop no.: "+i);
            Console.WriteLine("Apple");
            Thread.Sleep(1000);
        }
    }

    static void Task2()
    {
        for (int j = 1; j <= 3; j++)
        {

            Console.WriteLine("loop no.: " + j);
            Console.WriteLine("Banana");
            Thread.Sleep(1000);
        }
    }

    static void Task3()
    {
        for (int k = 1; k <= 3; k++)
        {

            Console.WriteLine("loop no.: " + k);
            Console.WriteLine("Cherry");
            Thread.Sleep(1000);
        }
    }

    static void Main()
    {
        Thread t1=new Thread(Task1);
        Thread t2=new Thread(Task2);    
        Thread t3=new Thread(Task3);    
        t1.Start();
        t2.Start();
        t3.Start();
        t1.Join();  
        t2.Join();
        t3.Join();  
   
    }
}



