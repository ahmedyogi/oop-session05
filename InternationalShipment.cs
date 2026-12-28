using System;

namespace ConsoleApp1;

public class InternationalShipment : Shipment, IInsurable
{

    #region props

    public string DestinationCountry
    {
        get;
        set;
    }

    public double CustomsFee
    {
        get;
        set
        {
            if (value >= 0)
                field = value;
        }
    }
    override public double EstimatedCost
    {
        get { return deliveryFee + (weight * 5) + CustomsFee; }
    }
    #endregion

    #region methods

    public InternationalShipment(string DestinationCountry,
        double CustomFee,
        string trackingCode,
        string description,
        double weight,
        double deliveryFee,
        DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        this.DestinationCountry = DestinationCountry;
        this.CustomsFee = CustomFee;
        trackingStatus = "Delivered";

    }
    public override void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"DeliveryFee: {DeliveryFee}");
        Console.WriteLine($"EstimatedCost: {EstimatedCost}");
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee}");
    }

    public virtual void GenerateCustomsReport()
    {

    }


    public double CalculateInsurance()
    {
        return EstimatedCost - 12 / 100.0 * EstimatedCost;
    }


    #endregion
}


