using ExamBooking.BusinessLogic;

// Generic resource for all non room types. for example, pencil, chair
public class GenericResource : Resource
{
    public GenericResource() { }

    // Custom constructor for manual creation
    public GenericResource(string name, string type, int quantity, bool isAvailable, string category, int? capacity, DateTime expiry)
        : base(name, type, quantity, isAvailable, category, capacity, expiry)
    {
    }

    public override bool IsAvailableDuring(DateTime startTime, DateTime endTime)
    {
        return ExpiryDate > DateTime.UtcNow && IsAvailable;
    }
}
