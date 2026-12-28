using System;

namespace ConsoleApp1;

public static class DeliveryUtilities
{
    public static void PrintSeparator()
    {
        for(int i = 0;i<50; i++)
        {
            Console.Write("-");
        }
        Console.WriteLine(" ");
    }
    public static void PrintSystemTitle()
    {
        Console.WriteLine("Shipment Management System");
    }
}

