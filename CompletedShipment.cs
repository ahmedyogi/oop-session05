using System;


namespace ConsoleApp1;

public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string trackingCode) : base(trackingCode)
    {
        trackingStatus = "Delivered";
    }

    public override void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"DeliveryFee: {DeliveryFee}");
        Console.WriteLine($"EstimatedCost: {EstimatedCost}");
    }



    public override double EstimatedCost{get;}
       
}

