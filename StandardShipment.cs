using System;

namespace ConsoleApp1;

public class StandardShipment : Shipment, IInsurable
{
    public StandardShipment(string trackingCode,
        string description,
        double weight,
        double deliveryFee,
        DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        trackingStatus = "Ready";
    }


    public override double EstimatedCost
    {
        get
        {
            return deliveryFee + (weight * 5);
        }
    }

    public override void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"DeliveryFee: {DeliveryFee}");
        Console.WriteLine($"EstimatedCost: {EstimatedCost}");

    }


    public double CalculateInsurance()
    {
        return EstimatedCost - 5 / 100.0 * EstimatedCost;
    }


}

