namespace ConsoleApp1;

public abstract partial class Shipment : ITrackable
{
    protected string trackingStatus = "Pending";

    public string GetTrackingStatus() => trackingStatus;

    // ITrackable uses the original lowercase method name.
    public string getTrackingStatus() => GetTrackingStatus();

    public void UpdateTrackingStatus(string newStatus)
    {
        if (string.IsNullOrWhiteSpace(newStatus) || newStatus == trackingStatus)
            return;

        trackingStatus = newStatus;
        OnTrackingStatusChanged();
    }

    partial void OnTrackingStatusChanged()
    {
        Console.WriteLine($"{TrackingCode} status changed to {trackingStatus}");
    }
}
