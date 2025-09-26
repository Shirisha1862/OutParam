using System;
using System.Threading;

class Program
{
    static void Main()
    {
        int x = 10;
        Program obj = new Program();
        // Creating another thread to watch the variable
        Thread t1 = new Thread(() =>
        {
            Thread.Sleep(500); // pausing before main assigns
            Console.WriteLine("t1 thread sees value (before assignment): " + x);
        });

        t1.Start();
        obj.Meth(out x);

        t1.Join(); // waiting
        Console.WriteLine("Main thread final val: " + x);
    }

    void Meth(out int x)
    {
        // pause before assigning
        Thread.Sleep(1000);
        x = 42; // assigning the val after sleep
    }
}
