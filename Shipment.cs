using System;

namespace ConsoleApp1;

public abstract partial class Shipment
{
    #region props
    protected string trackingCode = "";
    protected string description = "";
    protected double weight;
    protected double deliveryFee;

    protected static int TotalShipmentsCreated;

    public DeliveryAddress Destination { get; set; }

    public string TrackingCode
    {
        get { return trackingCode; }
        private set { if (!string.IsNullOrWhiteSpace(value)) trackingCode = value; }
    }

    public string Description
    {
        get { return description; }
        set { if (!string.IsNullOrWhiteSpace(value)) description = value; }
    }

    public double Weight
    {
        get { return weight; }
        set { if (value > 0) weight = value; }
    }

    public double DeliveryFee
    {
        get { return deliveryFee; }
        private set { if (value > 0) deliveryFee = value; }
    }

    #endregion


    #region constructors

    public Shipment(string trackingCode)
    {
        Destination = new DeliveryAddress();

        TrackingCode = trackingCode;

        TotalShipmentsCreated += 1;
    }

    public Shipment(string trackingCode,
     string description,
      double weight,
      double deliveryFee,
       DeliveryAddress destination) : this(trackingCode)
    {
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("static initialization happened...");
    }


    #endregion


    #region methods

    public abstract double EstimatedCost { get; }
    public void UpdateDeliveryFee(double newFee)
    {
        DeliveryFee = newFee;
    }

    public abstract void PrintShipment();

    public void updateWeight(double newWeight)
    {
        Weight = newWeight;
    }

    public void updateWeight(double newWeight, double extraPackage)
    {
        Weight += newWeight + extraPackage;
    }

    public virtual Shipment CopyShipment(Shipment shipment)
    {
        return shipment.ShallowCopy();
    }

    public Shipment ShallowCopy()
    {
        // MemberwiseClone skips the constructor, so count the new shipment here.
        Shipment copy = (Shipment)MemberwiseClone();
        TotalShipmentsCreated++;
        return copy;
    }

    public Shipment DeepCopy()
    {
        Shipment copy = ShallowCopy();
        copy.Destination = new DeliveryAddress(
            Destination.City, Destination.Street, Destination.BuildingNumber);
        return copy;
    }

    // Keep calls from the previous assignment working.
    public virtual Shipment ShallowCopy(Shipment shipment) => shipment.ShallowCopy();
    public virtual Shipment DeepCopy(Shipment shipment) => shipment.DeepCopy();

    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }


    partial void OnTrackingStatusChanged();


    #endregion

}


