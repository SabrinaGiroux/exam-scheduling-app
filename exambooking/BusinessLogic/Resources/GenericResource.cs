using ExamBooking.BusinessLogic;

// Generic resource for all non room types. for example, pencil, chair
//This excludes room type resources
public class GenericResource : Resource
{
    public GenericResource() { }

    //constructor for initializing a generic resource with details.
    public GenericResource(string name, string type, int quantity, bool isAvailable, string category, int? capacity, DateTime expiry)
        : base(name, type, quantity, isAvailable, category, capacity, expiry)
    {
        ResourceType = "GenericResource";
    }

    /// <summary>
    /// Determines if this resource is available for use during a given time
    /// A resource is considered available if: It is marked as available & Its expiry date is in the future
    /// </summary>
    public override bool IsAvailableDuring(DateTime startTime, DateTime endTime)
    {
        return ExpiryDate > DateTime.UtcNow && IsAvailable;
    }
}
