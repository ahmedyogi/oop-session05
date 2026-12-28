using System;


using ConsoleApp1;

internal class Program
{
  static void Main(string[] args)
  {
    #region part 1
    /*
        Q1
          a)if it's value type it copyes the value, if it's ref type it copies the ref
          b)yes it creates a new object, but copies the vlaues and refrences of it
          c)copying an object creates a new object with independent identity,copying it's refrence points to the same object at the memory

        Q2)
          a)when copying an object. it copies the value types and copies the refrence so they both point to the same obj
          b)it's the same but it make a whole new object with independent identity even for the refrences type
          c)they share the same refrence
          d)they points to different refrences
          e)whn i want to change the second object refrence type value and doesn't affect the first object

        Q3)
          a)it's a field shared accros all instances
          b)a static method is a method that belongs to a class not an instance,no it can't
          c)a static ctor is only called once after initializing first field in the class
          d)a static class is a class that cannot create an instance of


        Q4)
          a) it's a method added to existing class or type
          b) this keyword
          c) in a static class
          d) no it can't

        Q5)
          a) it's a class divided into many files
          b) so multiple teams can work on the same class at the same time
          c) it's a method that has a signutre at a file and it's implementation at another file
          d) it doesn't give an error 


    */


    #endregion


    DeliveryAddress deliveryAddress1 = new("Cairo", "HARAM", 3);
    StandardShipment standardShipment = new("SH001", "LAPTOP", 12.4, 12, deliveryAddress1);

    Console.WriteLine("Reference assignment");
    StandardShipment standardShipment2 = standardShipment;
    Console.WriteLine($"Same shipment: {ReferenceEquals(standardShipment, standardShipment2)}");
    standardShipment2.Destination.City = "Giza";
    Console.WriteLine($"first shipment after changing second shipment: {standardShipment.Destination}");

    DeliveryUtilities.PrintSeparator();
    Console.WriteLine("Shallow copy");
    Shipment shallowShipment = standardShipment.ShallowCopy();
    Console.WriteLine($"Same address: {ReferenceEquals(standardShipment.Destination, shallowShipment.Destination)}");
    shallowShipment.Destination.City = "Alexandria";
    Console.WriteLine($"Original: {standardShipment.Destination} | Shallow: {shallowShipment.Destination}");

    DeliveryUtilities.PrintSeparator();
    Console.WriteLine("Deep copy");
    Shipment deep = standardShipment.DeepCopy();
    Console.WriteLine($"Same address: {ReferenceEquals(standardShipment.Destination, deep.Destination)}");
    deep.Destination.City = "Aswan";
    Console.WriteLine($"Original: {standardShipment.Destination} | Deep: {deep.Destination}");

    DeliveryUtilities.PrintSeparator();
    Console.WriteLine("Tracking and others");
    standardShipment.UpdateTrackingStatus("In Transit");
    Console.WriteLine(standardShipment.GetSummary());
    Console.WriteLine($"Delivered: {standardShipment.IsDelivered()}");
    standardShipment.UpdateTrackingStatus("Delivered");
    Console.WriteLine(standardShipment.GetSummary());
    Console.WriteLine($"Delivered: {standardShipment.IsDelivered()}");

    DeliveryUtilities.PrintSeparator();
    Console.WriteLine("اتمنى درجة حلوة بقا عشان ضهري وجعني");
  }
}
